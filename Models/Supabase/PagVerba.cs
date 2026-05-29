using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_verba")]
    public class PagVerba : BaseModel
    {
        [PrimaryKey("verba", false)]
        [Column("verba")]
        public int Verba { get; set; }

        [Column("descricao")]
        public string Descricao { get; set; }

        [Column("referencia")]
        public int? Referencia { get; set; }

        [Column("porcentagem")]
        public decimal? Porcentagem { get; set; }

        [Column("tipo")]
        public int? Tipo { get; set; }

        [Column("multiplos_movimentos")]
        public bool? MultiplosMovimentos { get; set; }

        [Column("conta_debito")]
        public string ContaDebito { get; set; }

        [Column("conta_credito")]
        public string ContaCredito { get; set; }

        [Column("cod_hist")]
        public int? CodHist { get; set; }

        [Column("abreviado")]
        public string Abreviado { get; set; }
    }
}
