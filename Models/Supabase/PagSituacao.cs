using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_situacao")]
    public class PagSituacao : BaseModel
    {
        [PrimaryKey("situacao", false)]
        [Column("situacao")]
        public int Situacao { get; set; }

        [Column("descricao")]
        public string Descricao { get; set; }

        [Column("tipo")]
        public int? Tipo { get; set; }

        [Column("cod_mov_sefip")]
        public string CodMovSefip { get; set; }

        [Column("agrupa")]
        public int? Agrupa { get; set; }

        [Column("cod_esocial")]
        public string CodEsocial { get; set; }
    }
}
