using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_diretoria")]
    public class PagDiretoria : BaseModel
    {
        [PrimaryKey("diretoria", false)]
        [Column("diretoria")]
        public int Diretoria { get; set; }

        [Column("descricao")]
        public string Descricao { get; set; }
    }
}
