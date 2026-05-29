using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_movimento_hist")]
    public class PagMovimentoHist : BaseModel
    {
        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("mes")]
        public long Mes { get; set; }

        [Column("ano")]
        public long Ano { get; set; }

        [Column("processo")]
        public long Processo { get; set; }

        [Column("verba")]
        public long Verba { get; set; }

        [Column("dias")]
        public int? Dias { get; set; }

        [Column("horas")]
        public int? Horas { get; set; }

        [Column("minutos")]
        public int? Minutos { get; set; }

        [Column("valor")]
        public decimal? Valor { get; set; }

        [Column("tipo")]
        public short? Tipo { get; set; }

        [Column("status")]
        public short? Status { get; set; }

        [Column("etapa")]
        public short? Etapa { get; set; }
    }
}
