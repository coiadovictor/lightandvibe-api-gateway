using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_emprestimo")]
    public class PagEmprestimo : BaseModel
    {
        [Column("contrato")]
        public string Contrato { get; set; }

        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("valor")]
        public decimal? Valor { get; set; }

        [Column("parcelas")]
        public long? Parcelas { get; set; }

        [Column("mensal")]
        public decimal? Mensal { get; set; }

        [Column("inicio")]
        public DateTime? Inicio { get; set; }

        [Column("fim")]
        public DateTime? Fim { get; set; }

        [Column("consignar")]
        public string Consignar { get; set; }

        [Column("tipo")]
        public long? Tipo { get; set; }

        [Column("banco")]
        public string Banco { get; set; }
    }
}
