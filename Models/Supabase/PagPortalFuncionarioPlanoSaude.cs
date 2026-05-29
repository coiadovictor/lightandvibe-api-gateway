using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_portal_funcionario_plano_saude")]
    public class PagPortalFuncionarioPlanoSaude : BaseModel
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
        public DateTime? DataRealizacao { get; set; }

        [Column("codprestador")]
        public string CodPrestador { get; set; }

        [Column("descricaoprestador")]
        public string DescricaoPrestador { get; set; }

        [Column("qtde")]
        public double? Qtde { get; set; }

        [Column("mes")]
        public int? Mes { get; set; }

        [Column("ano")]
        public int? Ano { get; set; }

        [Column("valor")]
        public decimal? Valor { get; set; }

        [Column("valorcopart")]
        public decimal? ValorCopart { get; set; }

        [Column("data_baixa")]
        public DateTime? DataBaixa { get; set; }

        [Column("id_plano_saude")]
        public int? IdPlanoSaude { get; set; }

        [Column("id_plano_saude_pagamento")]
        public int? IdPlanoSaudePagamento { get; set; }

        [Column("profissional_executante")]
        public string ProfissionalExecutante { get; set; }

        [Column("cpf")]
        public string Cpf { get; set; }

        [Column("limite_coparticipacao")]
        public decimal? LimiteCoparticipacao { get; set; }
    }
}
