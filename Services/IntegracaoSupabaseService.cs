using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using LightAndVibe.ApiGateway.DAL;
using LightAndVibe.ApiGateway.Models.Supabase;
using Microsoft.Extensions.Logging;
using Postgrest.Models;
using Supabase;

namespace LightAndVibe.ApiGateway.Services
{
    public class ResultadoIntegracao
    {
        public int Sucessos { get; set; }
        public int Falhas { get; set; }
        public int Quantidade { get; set; }
        public List<string> Detalhes { get; } = new();
    }

    /// <summary>
    /// Concentra TODA a escrita no Supabase. Portado de
    /// Yak.RH.Automacao.Supabase/Jobs/Servicos/IntegracaoAgendada/ServicoIntegracaoAgendada.cs,
    /// incluindo as regras especiais (ocorrência 87 -> senha; situação 2/3 -> delete em cascata).
    /// </summary>
    public class IntegracaoSupabaseService
    {
        private readonly SupabaseClient _supabaseClient;
        private readonly ILogger<IntegracaoSupabaseService> _logger;
        private readonly Dictionary<string, Type> _tabelasSupabase;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public IntegracaoSupabaseService(SupabaseClient supabaseClient, ILogger<IntegracaoSupabaseService> logger)
        {
            _supabaseClient = supabaseClient;
            _logger = logger;

            // Mapeamento de tabelas legado -> tipo Supabase (idêntico ao app legado)
            _tabelasSupabase = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
            {
                { "pag_cargo_novo", typeof(PagCargoNovo) },
                { "pag_diretoria", typeof(PagDiretoria) },
                { "pag_secao", typeof(PagSecao) },
                { "pag_situacao", typeof(PagSituacao) },
                { "pag_verba", typeof(PagVerba) },
                { "pag_tipo_parcela_ferias", typeof(PagTipoParcelaFerias) },
                { "fat_destinatario", typeof(FatDestinatario) },
                { "fat_destinatario_pfisica", typeof(FatDestinatarioPfisica) },
                { "fat_depto", typeof(FatDepto) },
                { "pag_funcionario", typeof(PagFuncionario) },
                { "pag_funcionario_senha", typeof(PagFuncionarioSenha) },
                { "pag_funcionario_plano_saude", typeof(PagFuncionarioPlanoSaude) },
                { "pag_funcionario_situacao", typeof(PagFuncionarioSituacao) },
                { "pag_portal_funcionario_plano_saude", typeof(PagPortalFuncionarioPlanoSaude) },
                { "pag_emprestimo", typeof(PagEmprestimo) },
                { "pag_emprestimo_movimento", typeof(PagEmprestimoMovimento) },
                { "pag_ferias", typeof(PagFerias) },
                { "pag_movimento_hist", typeof(PagMovimentoHist) },
                { "pag_movimento_ferias", typeof(PagMovimentoFerias) }
            };
        }

        /// <summary>
        /// Processa uma operação de integração. <paramref name="dadosJson"/> é o JSON cru
        /// de "dados" (objeto único ou array) já descriptografado.
        /// </summary>
        public async Task<ResultadoIntegracao> ProcessarAsync(string tabela, string acao, string dadosJson)
        {
            var resultado = new ResultadoIntegracao();

            // fat_destinatario_ocorrencia é mapeado para pag_funcionario_senha (regra especial)
            var chaveTipo = tabela.Equals("fat_destinatario_ocorrencia", StringComparison.OrdinalIgnoreCase)
                ? "pag_funcionario_senha"
                : tabela;

            if (!_tabelasSupabase.TryGetValue(chaveTipo, out var tipoModel))
                throw new Exception($"Tabela '{tabela}' não possui mapeamento no Supabase");

            var client = await _supabaseClient.GetClientAsync();

            switch ((acao ?? string.Empty).ToUpperInvariant())
            {
                case "INSERT":
                case "UPDATE":
                    await ProcessarUpsertAsync(client, tipoModel, dadosJson, tabela, resultado);
                    break;

                case "DELETE":
                    await ProcessarDeleteAsync(client, tipoModel, dadosJson, tabela, resultado);
                    break;

                default:
                    throw new Exception($"Ação '{acao}' não suportada");
            }

            return resultado;
        }

        // ------------------------------------------------------------------
        // UPSERT
        // ------------------------------------------------------------------
        private async Task ProcessarUpsertAsync(Client client, Type tipoModel, string dadosJson, string nomeTabela, ResultadoIntegracao resultado)
        {
            // Regra especial: fat_destinatario_ocorrencia com ocorrencia=87 -> pag_funcionario_senha
            if (nomeTabela.Equals("fat_destinatario_ocorrencia", StringComparison.OrdinalIgnoreCase))
            {
                await ProcessarFatDestinatarioOcorrenciaAsync(client, dadosJson, resultado);
                return;
            }

            // Regra especial: pag_funcionario com situacao 2 ou 3 -> DELETE em cascata
            if (nomeTabela.Equals("pag_funcionario", StringComparison.OrdinalIgnoreCase))
            {
                var processouDelete = await VerificarDeleteCascataPagFuncionarioAsync(client, dadosJson, resultado);
                if (processouDelete)
                    return; // já processou o delete em cascata, não faz upsert
            }

            using var doc = JsonDocument.Parse(dadosJson);

            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                // Upsert em lote (array de objetos)
                var lista = (IList)JsonSerializer.Deserialize(dadosJson, typeof(List<>).MakeGenericType(tipoModel), JsonOpts);
                var qtde = lista?.Count ?? 0;
                resultado.Quantidade += qtde;

                if (qtde == 0)
                    return;

                try
                {
                    await UpsertLoteAsync(client, tipoModel, lista);
                    resultado.Sucessos += qtde;
                }
                catch (Exception ex)
                {
                    resultado.Falhas += qtde;
                    resultado.Detalhes.Add($"Falha no upsert em lote de {nomeTabela}: {ex.Message}");
                    throw;
                }
            }
            else
            {
                // Objeto único
                resultado.Quantidade += 1;
                var objeto = JsonSerializer.Deserialize(dadosJson, tipoModel, JsonOpts);
                try
                {
                    await UpsertUmAsync(client, tipoModel, objeto);
                    resultado.Sucessos += 1;
                }
                catch (Exception ex)
                {
                    resultado.Falhas += 1;
                    resultado.Detalhes.Add($"Falha no upsert de {nomeTabela}: {ex.Message}");
                    throw;
                }
            }
        }

        private async Task ProcessarFatDestinatarioOcorrenciaAsync(Client client, string dadosJson, ResultadoIntegracao resultado)
        {
            _logger.LogInformation("Processando fat_destinatario_ocorrencia (regra ocorrência 87)...");

            foreach (var elemento in EnumerarElementos(dadosJson))
            {
                if (!elemento.TryGetProperty("ocorrencia", out var ocorrenciaValue))
                    continue;

                int ocorrencia = 0;
                if (ocorrenciaValue.ValueKind == JsonValueKind.Number)
                    ocorrencia = ocorrenciaValue.GetInt32();
                else if (ocorrenciaValue.ValueKind == JsonValueKind.String)
                    int.TryParse(ocorrenciaValue.GetString(), out ocorrencia);

                if (ocorrencia != 87)
                    continue;

                string destinatario = elemento.TryGetProperty("destinatario", out var d) ? d.GetString()?.Trim() : null;
                string complemento = elemento.TryGetProperty("complemento", out var c) ? c.GetString()?.Trim() : null;

                resultado.Quantidade += 1;

                if (!string.IsNullOrEmpty(destinatario) && !string.IsNullOrEmpty(complemento))
                {
                    var funcionarioSenha = new PagFuncionarioSenha
                    {
                        Funcionario = destinatario,
                        Senha = complemento,
                        CreatedAt = DateTime.Now
                    };
                    await client.From<PagFuncionarioSenha>().Upsert(funcionarioSenha);
                    resultado.Sucessos += 1;
                    _logger.LogInformation("Senha inserida para funcionário {Funcionario}", destinatario);
                }
                else
                {
                    resultado.Falhas += 1;
                    resultado.Detalhes.Add("Ocorrência 87 com destinatario/complemento vazios");
                }
            }
        }

        private async Task<bool> VerificarDeleteCascataPagFuncionarioAsync(Client client, string dadosJson, ResultadoIntegracao resultado)
        {
            bool processouDelete = false;

            foreach (var elemento in EnumerarElementos(dadosJson))
            {
                if (!elemento.TryGetProperty("situacao", out var situacaoValue))
                    continue;

                long situacao = 0;
                if (situacaoValue.ValueKind == JsonValueKind.Number)
                    situacao = situacaoValue.GetInt64();
                else if (situacaoValue.ValueKind == JsonValueKind.String)
                    long.TryParse(situacaoValue.GetString(), out situacao);

                if (situacao != 2 && situacao != 3)
                    continue;

                string funcionario = elemento.TryGetProperty("funcionario", out var f) ? f.GetString()?.Trim() : null;
                if (!string.IsNullOrEmpty(funcionario))
                {
                    _logger.LogInformation("Situação {Situacao} detectada - DELETE em cascata para funcionário {Funcionario}", situacao, funcionario);
                    await ExecutarDeleteCascataAsync(client, funcionario);
                    resultado.Quantidade += 1;
                    resultado.Sucessos += 1;
                    processouDelete = true;
                }
            }

            return processouDelete;
        }

        private async Task ExecutarDeleteCascataAsync(Client client, string funcionario)
        {
            // (tabela, tipo, coluna que referencia o funcionário) — ordem importa para FKs
            var tabelasParaDeletar = new List<(string tabela, Type tipo, string coluna)>
            {
                ("pag_funcionario_senha", typeof(PagFuncionarioSenha), "funcionario"),
                ("pag_funcionario_plano_saude", typeof(PagFuncionarioPlanoSaude), "funcionario"),
                ("pag_movimento_ferias", typeof(PagMovimentoFerias), "funcionario"),
                ("pag_ferias", typeof(PagFerias), "funcionario"),
                ("pag_movimento_hist", typeof(PagMovimentoHist), "funcionario"),
                ("fat_destinatario_pfisica", typeof(FatDestinatarioPfisica), "destinatario"),
                ("fat_depto", typeof(FatDepto), "destinatario"),
                ("fat_destinatario", typeof(FatDestinatario), "destinatario"),
                ("pag_funcionario", typeof(PagFuncionario), "funcionario") // por último
            };

            foreach (var (tabela, tipo, coluna) in tabelasParaDeletar)
            {
                try
                {
                    await DeletePorFiltroAsync(client, tipo, coluna, funcionario);
                    _logger.LogInformation("Deletado de {Tabela} (funcionário {Funcionario})", tabela, funcionario);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("404") || ex.Message.Contains("not found") || ex.Message.Contains("No rows"))
                        _logger.LogInformation("Nenhum registro em {Tabela} para funcionário {Funcionario}", tabela, funcionario);
                    else
                        _logger.LogWarning("Erro ao deletar de {Tabela}: {Erro}", tabela, ex.Message);
                }
            }
        }

        // ------------------------------------------------------------------
        // DELETE
        // ------------------------------------------------------------------
        private async Task ProcessarDeleteAsync(Client client, Type tipoModel, string dadosJson, string nomeTabela, ResultadoIntegracao resultado)
        {
            // Regra especial: DELETE de fat_destinatario_ocorrencia -> DELETE de pag_funcionario_senha
            if (nomeTabela.Equals("fat_destinatario_ocorrencia", StringComparison.OrdinalIgnoreCase))
            {
                await ProcessarDeleteFatDestinatarioOcorrenciaAsync(client, dadosJson, resultado);
                return;
            }

            // NOTA: o app legado original concatenava as PKs numa string e chamava Delete(string),
            // o que não corresponde à API do Postgrest. Aqui aplicamos o padrão que de fato funciona
            // (Filter por cada coluna da PK + Delete), igual ao usado no delete em cascata.
            foreach (var elemento in EnumerarElementos(dadosJson))
            {
                var filtros = ExtrairChavePrimaria(elemento, nomeTabela);
                if (filtros == null || filtros.Count == 0)
                    throw new Exception($"Não foi possível extrair chave primária para DELETE na tabela {nomeTabela}");

                resultado.Quantidade += 1;
                try
                {
                    await DeletePorFiltrosAsync(client, tipoModel, filtros);
                    resultado.Sucessos += 1;
                }
                catch (Exception ex)
                {
                    resultado.Falhas += 1;
                    resultado.Detalhes.Add($"Falha no delete de {nomeTabela}: {ex.Message}");
                    throw;
                }
            }
        }

        private async Task ProcessarDeleteFatDestinatarioOcorrenciaAsync(Client client, string dadosJson, ResultadoIntegracao resultado)
        {
            _logger.LogInformation("Processando DELETE de fat_destinatario_ocorrencia...");

            foreach (var elemento in EnumerarElementos(dadosJson))
            {
                string destinatario = elemento.TryGetProperty("destinatario", out var d) ? d.GetString()?.Trim() : null;
                resultado.Quantidade += 1;

                if (string.IsNullOrEmpty(destinatario))
                {
                    resultado.Falhas += 1;
                    resultado.Detalhes.Add("Destinatario vazio no DELETE de fat_destinatario_ocorrencia");
                    continue;
                }

                await client.From<PagFuncionarioSenha>()
                    .Filter("funcionario", Postgrest.Constants.Operator.Equals, destinatario)
                    .Delete();
                resultado.Sucessos += 1;
                _logger.LogInformation("Senha deletada do funcionário {Funcionario}", destinatario);
            }
        }

        private Dictionary<string, string> ExtrairChavePrimaria(JsonElement root, string nomeTabela)
        {
            var chavesPrimarias = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "pag_funcionario", new[] { "funcionario" } },
                { "pag_cargo_novo", new[] { "cargo", "empresa" } },
                { "pag_diretoria", new[] { "diretoria" } },
                { "pag_secao", new[] { "secao" } },
                { "pag_situacao", new[] { "situacao" } },
                { "pag_verba", new[] { "verba" } },
                { "fat_destinatario", new[] { "destinatario" } },
                { "fat_destinatario_pfisica", new[] { "destinatario" } },
                { "fat_depto", new[] { "destinatario" } },
                { "pag_funcionario_situacao", new[] { "funcionario", "situacao", "data_inicio" } },
                { "pag_movimento_hist", new[] { "funcionario", "mes", "ano", "processo", "verba" } }
            };

            if (!chavesPrimarias.TryGetValue(nomeTabela, out var campos))
                return null;

            var filtros = new Dictionary<string, string>();
            foreach (var campo in campos)
            {
                if (root.TryGetProperty(campo, out var valor))
                    filtros[campo] = valor.ToString();
            }
            return filtros;
        }

        // ------------------------------------------------------------------
        // Helpers genéricos (a resolução do overload correto do Postgrest é
        // feita pelo compilador via MakeGenericMethod sobre estes métodos).
        // ------------------------------------------------------------------
        private Task UpsertLoteAsync(Client client, Type tipoModel, IList lista)
        {
            var metodo = typeof(IntegracaoSupabaseService)
                .GetMethod(nameof(UpsertLoteGenerico), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .MakeGenericMethod(tipoModel);
            return (Task)metodo.Invoke(this, new object[] { client, lista });
        }

        private async Task UpsertLoteGenerico<T>(Client client, IList lista) where T : BaseModel, new()
        {
            var tipados = new List<T>(lista.Count);
            foreach (var item in lista)
                tipados.Add((T)item);
            await client.From<T>().Upsert(tipados);
        }

        private Task UpsertUmAsync(Client client, Type tipoModel, object item)
        {
            var metodo = typeof(IntegracaoSupabaseService)
                .GetMethod(nameof(UpsertUmGenerico), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .MakeGenericMethod(tipoModel);
            return (Task)metodo.Invoke(this, new object[] { client, item });
        }

        private async Task UpsertUmGenerico<T>(Client client, object item) where T : BaseModel, new()
        {
            await client.From<T>().Upsert((T)item);
        }

        private Task DeletePorFiltroAsync(Client client, Type tipoModel, string coluna, string valor)
            => DeletePorFiltrosAsync(client, tipoModel, new Dictionary<string, string> { { coluna, valor } });

        private Task DeletePorFiltrosAsync(Client client, Type tipoModel, Dictionary<string, string> filtros)
        {
            var metodo = typeof(IntegracaoSupabaseService)
                .GetMethod(nameof(DeletePorFiltrosGenerico), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .MakeGenericMethod(tipoModel);
            return (Task)metodo.Invoke(this, new object[] { client, filtros });
        }

        private async Task DeletePorFiltrosGenerico<T>(Client client, Dictionary<string, string> filtros) where T : BaseModel, new()
        {
            dynamic query = client.From<T>();
            foreach (var kv in filtros)
                query = query.Filter(kv.Key, Postgrest.Constants.Operator.Equals, kv.Value);
            await query.Delete();
        }

        // ------------------------------------------------------------------
        private static IEnumerable<JsonElement> EnumerarElementos(string dadosJson)
        {
            using var doc = JsonDocument.Parse(dadosJson);
            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var el in doc.RootElement.EnumerateArray())
                    yield return el.Clone();
            }
            else
            {
                yield return doc.RootElement.Clone();
            }
        }
    }
}
