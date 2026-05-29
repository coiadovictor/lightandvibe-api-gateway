using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    /// <summary>
    /// Auditoria de cada chamada recebida pelo gateway. Consultada pela aplicação
    /// controladora do usuário para acompanhar as integrações.
    /// </summary>
    [Table("controle_integracao")]
    public class ControleIntegracao : BaseModel
    {
        [PrimaryKey("id", false)]
        [Column("id")]
        public long Id { get; set; }

        [Column("endpoint")]
        public string Endpoint { get; set; }

        [Column("tabela")]
        public string Tabela { get; set; }

        [Column("acao")]
        public string Acao { get; set; }

        /// <summary>IP ou DNS de quem chamou o gateway.</summary>
        [Column("origem")]
        public string Origem { get; set; }

        [Column("quantidade_registros")]
        public int? QuantidadeRegistros { get; set; }

        /// <summary>em_andamento | erro | sucesso</summary>
        [Column("situacao")]
        public string Situacao { get; set; }

        [Column("mensagem_erro")]
        public string MensagemErro { get; set; }

        [Column("data_inicio")]
        public DateTime? DataInicio { get; set; }

        [Column("data_fim")]
        public DateTime? DataFim { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
