using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_emprestimo_movimento")]
    public class PagEmprestimoMovimento : BaseModel
    {
        [Column("contrato")]
        public string Contrato { get; set; }

        [Column("data")]
        public DateTime? Data { get; set; }

        [Column("valor")]
        public decimal? Valor { get; set; }

        [Column("operacao")]
        public string Operacao { get; set; }

        [Column("observacao")]
        public string Observacao { get; set; }
    }
}
