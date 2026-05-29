using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_secao")]
    public class PagSecao : BaseModel
    {
        [Column("empresa")]
        public string Empresa { get; set; }

        [PrimaryKey("secao", false)]
        [Column("secao")]
        public int Secao { get; set; }

        [Column("descricao")]
        public string Descricao { get; set; }

        [Column("centro_custos")]
        public string CentroCustos { get; set; }

        [Column("grupo_relatorio")]
        public int? GrupoRelatorio { get; set; }
    }
}
