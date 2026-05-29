using System;
using System.Text.Json;
using System.Threading.Tasks;
using LightAndVibe.ApiGateway.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LightAndVibe.ApiGateway.Controllers
{
    public class IntegracaoRequest
    {
        /// <summary>Envelope AES-256-GCM em Base64: Base64( nonce[12] || tag[16] || ciphertext ).</summary>
        public string Payload { get; set; }
    }

    [ApiController]
    [Route("api/integracao")]
    public class IntegracaoController : ControllerBase
    {
        private const string ApiKeyHeader = "X-Api-Key";

        private readonly CryptoService _crypto;
        private readonly IntegracaoSupabaseService _integracao;
        private readonly ControleIntegracaoService _controle;
        private readonly IConfiguration _configuration;
        private readonly ILogger<IntegracaoController> _logger;

        public IntegracaoController(
            CryptoService crypto,
            IntegracaoSupabaseService integracao,
            ControleIntegracaoService controle,
            IConfiguration configuration,
            ILogger<IntegracaoController> logger)
        {
            _crypto = crypto;
            _integracao = integracao;
            _controle = controle;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Recebe um payload criptografado para uma tabela/assunto, descriptografa,
        /// resolve o tipo e faz o upsert/delete no Supabase. Registra a auditoria em controle_integracao.
        /// </summary>
        [HttpPost("{tabela}")]
        public async Task<IActionResult> Receber(string tabela, [FromBody] IntegracaoRequest request)
        {
            var endpoint = $"/api/integracao/{tabela}";
            var origem = ObterOrigem();

            // 1) Autenticação por API key
            if (!ApiKeyValida())
            {
                _logger.LogWarning("Chamada rejeitada (X-Api-Key inválida) em {Endpoint} de {Origem}", endpoint, origem);
                return Unauthorized(new { erro = "X-Api-Key ausente ou inválida." });
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Payload))
                return BadRequest(new { erro = "Payload ausente." });

            // 2) Descriptografar
            string plaintext;
            try
            {
                plaintext = _crypto.Decrypt(request.Payload);
            }
            catch (Exception ex)
            {
                await RegistrarFalhaAsync(endpoint, tabela, null, origem, $"Falha ao descriptografar: {ex.Message}");
                return BadRequest(new { erro = "Falha ao descriptografar o payload." });
            }

            // 3) Parse do envelope { tabela, acao, dados }
            string acao;
            string dadosJson;
            int? quantidade;
            try
            {
                using var doc = JsonDocument.Parse(plaintext);
                var root = doc.RootElement;

                var tabelaPayload = root.TryGetProperty("tabela", out var t) ? t.GetString() : null;
                acao = root.TryGetProperty("acao", out var a) ? a.GetString() : null;

                if (!root.TryGetProperty("dados", out var dadosElement))
                {
                    await RegistrarFalhaAsync(endpoint, tabela, acao, origem, "Envelope sem 'dados'.");
                    return BadRequest(new { erro = "Envelope sem 'dados'." });
                }

                // Integridade da rota: a tabela do payload deve bater com a da rota
                if (!string.IsNullOrEmpty(tabelaPayload) &&
                    !string.Equals(tabelaPayload, tabela, StringComparison.OrdinalIgnoreCase))
                {
                    await RegistrarFalhaAsync(endpoint, tabela, acao, origem,
                        $"Tabela da rota ('{tabela}') diverge do payload ('{tabelaPayload}').");
                    return BadRequest(new { erro = "Tabela da rota diverge do payload." });
                }

                dadosJson = dadosElement.GetRawText();
                quantidade = dadosElement.ValueKind == JsonValueKind.Array ? dadosElement.GetArrayLength() : 1;
            }
            catch (Exception ex)
            {
                await RegistrarFalhaAsync(endpoint, tabela, null, origem, $"Envelope inválido: {ex.Message}");
                return BadRequest(new { erro = "Envelope inválido." });
            }

            // 4) Registrar início (em_andamento)
            var id = await _controle.RegistrarInicioAsync(endpoint, tabela, acao, origem, quantidade);

            // 5) Processar + finalizar auditoria
            try
            {
                var resultado = await _integracao.ProcessarAsync(tabela, acao, dadosJson);

                var situacao = resultado.Falhas == 0 ? ControleIntegracaoService.Sucesso : ControleIntegracaoService.Erro;
                var mensagem = resultado.Falhas == 0 ? null : string.Join(" | ", resultado.Detalhes);
                await _controle.FinalizarAsync(id, situacao, mensagem, resultado.Quantidade);

                return Ok(new
                {
                    tabela,
                    acao,
                    sucessos = resultado.Sucessos,
                    falhas = resultado.Falhas,
                    quantidade = resultado.Quantidade,
                    detalhes = resultado.Detalhes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar integração de {Tabela} ({Acao})", tabela, acao);
                await _controle.FinalizarAsync(id, ControleIntegracaoService.Erro, ex.Message, quantidade);
                return StatusCode(500, new { erro = ex.Message });
            }
        }

        private bool ApiKeyValida()
        {
            var esperada = _configuration["Integracao:ApiKey"];
            if (string.IsNullOrWhiteSpace(esperada))
                return false; // sem chave configurada, recusa por segurança

            return Request.Headers.TryGetValue(ApiKeyHeader, out var recebida)
                   && string.Equals(recebida.ToString(), esperada, StringComparison.Ordinal);
        }

        private string ObterOrigem()
        {
            // Atrás do proxy do EasyPanel, o ForwardedHeaders middleware já popula o RemoteIpAddress.
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (Request.Headers.TryGetValue("X-Forwarded-For", out var xff) && !string.IsNullOrWhiteSpace(xff))
                return xff.ToString().Split(',')[0].Trim();
            return ip;
        }

        private async Task RegistrarFalhaAsync(string endpoint, string tabela, string acao, string origem, string mensagem)
        {
            // Best-effort: cria a linha já como erro (início + fim) para o painel controlador enxergar a tentativa.
            var id = await _controle.RegistrarInicioAsync(endpoint, tabela, acao, origem, null);
            await _controle.FinalizarAsync(id, ControleIntegracaoService.Erro, mensagem, null);
        }
    }
}
