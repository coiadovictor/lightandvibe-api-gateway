using System;
using System.Linq;
using System.Threading.Tasks;
using LightAndVibe.ApiGateway.DAL;
using LightAndVibe.ApiGateway.Models.Supabase;
using Microsoft.Extensions.Logging;

namespace LightAndVibe.ApiGateway.Services
{
    /// <summary>
    /// Grava a auditoria de cada chamada em controle_integracao. As falhas aqui são
    /// logadas mas NÃO derrubam a integração principal (auditoria é complementar).
    /// </summary>
    public class ControleIntegracaoService
    {
        private readonly SupabaseClient _supabaseClient;
        private readonly ILogger<ControleIntegracaoService> _logger;

        public const string EmAndamento = "em_andamento";
        public const string Sucesso = "sucesso";
        public const string Erro = "erro";

        public ControleIntegracaoService(SupabaseClient supabaseClient, ILogger<ControleIntegracaoService> logger)
        {
            _supabaseClient = supabaseClient;
            _logger = logger;
        }

        /// <summary>Insere a linha "em_andamento" e devolve o id gerado (ou null se a auditoria falhar).</summary>
        public async Task<long?> RegistrarInicioAsync(string endpoint, string tabela, string acao, string origem, int? quantidade)
        {
            try
            {
                var client = await _supabaseClient.GetClientAsync();
                var registro = new ControleIntegracao
                {
                    Endpoint = endpoint,
                    Tabela = tabela,
                    Acao = acao,
                    Origem = origem,
                    QuantidadeRegistros = quantidade,
                    Situacao = EmAndamento,
                    DataInicio = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                var resposta = await client.From<ControleIntegracao>().Insert(registro);
                return resposta?.Models?.FirstOrDefault()?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Falha ao registrar início em controle_integracao: {Erro}", ex.Message);
                return null;
            }
        }

        /// <summary>Atualiza a linha para sucesso/erro com data_fim e mensagem.</summary>
        public async Task FinalizarAsync(long? id, string situacao, string mensagemErro, int? quantidade)
        {
            if (id == null)
                return;

            try
            {
                var client = await _supabaseClient.GetClientAsync();
                await client.From<ControleIntegracao>()
                    .Where(x => x.Id == id.Value)
                    .Set(x => x.Situacao, situacao)
                    .Set(x => x.DataFim, (DateTime?)DateTime.UtcNow)
                    .Set(x => x.MensagemErro, mensagemErro)
                    .Set(x => x.QuantidadeRegistros, quantidade)
                    .Update();
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Falha ao finalizar controle_integracao id={Id}: {Erro}", id, ex.Message);
            }
        }
    }
}
