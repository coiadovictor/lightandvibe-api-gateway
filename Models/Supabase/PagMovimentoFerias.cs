using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_movimento_ferias")]
    public class PagMovimentoFerias : BaseModel
    {
        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("mes")]
        public long? Mes { get; set; }

        [Column("ano")]
        public long? Ano { get; set; }

        [Column("verba")]
        public string Verba { get; set; }

        [Column("dias")]
        public string Dias { get; set; }

        [Column("horas")]
        public string Horas { get; set; }

        [Column("minutos")]
        public string Minutos { get; set; }

        [Column("valor")]
        public decimal? Valor { get; set; }

        [Column("inicio_aquis")]
        public DateTime? InicioAquis { get; set; }

        [Column("termino_aquis")]
        public DateTime? TerminoAquis { get; set; }

        [Column("inicio_gozo")]
        public string InicioGozo { get; set; }

        [Column("termino_gozo")]
        public string TerminoGozo { get; set; }

        [Column("tipo")]
        public string Tipo { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("dias_ferias")]
        public string DiasFerias { get; set; }

        [Column("dias_abono")]
        public string DiasAbono { get; set; }

        [Column("adiant13sal")]
        public string Adiant13Sal { get; set; }

        [Column("data_pagto")]
        public string DataPagto { get; set; }

        [Column("obs")]
        public string Obs { get; set; }

        [Column("data_aviso")]
        public string DataAviso { get; set; }

        [Column("inicio_abono")]
        public string InicioAbono { get; set; }

        [Column("termino_abono")]
        public string TerminoAbono { get; set; }

        [Column("data_transmissao")]
        public string DataTransmissao { get; set; }

        [Column("complemento_vt")]
        public string ComplementoVt { get; set; }

        [Column("adiantamento")]
        public string Adiantamento { get; set; }

        [Column("parcela")]
        public string Parcela { get; set; }
    }
}
