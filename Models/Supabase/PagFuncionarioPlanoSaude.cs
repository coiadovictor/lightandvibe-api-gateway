using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_funcionario_plano_saude")]
    public class PagFuncionarioPlanoSaude : BaseModel
    {
        [Column("titular")]
        public string Titular { get; set; }

        [Column("beneficiario")]
        public string Beneficiario { get; set; }

        [Column("carteira")]
        public string Carteira { get; set; }

        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("codprocedimento")]
        public string CodProcedimento { get; set; }

        [Column("descricaoprocedimento")]
        public string DescricaoProcedimento { get; set; }

        [Column("datarealizacao")]
        public string DataRealizacao { get; set; }

        [Column("descricaoprestador")]
        public string DescricaoPrestador { get; set; }

        [Column("qtde")]
        public int? Qtde { get; set; }

        [Column("mes")]
        public int? Mes { get; set; }

        [Column("ano")]
        public int? Ano { get; set; }

        [Column("valor")]
        public double? Valor { get; set; }

        [Column("valorcopart")]
        public double? ValorCopart { get; set; }

        [Column("cpf")]
        public string Cpf { get; set; }

        [Column("limite_coparticipacao")]
        public decimal? LimiteCoparticipacao { get; set; }
    }
}
