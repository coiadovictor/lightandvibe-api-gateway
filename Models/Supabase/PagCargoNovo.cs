using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_cargo_novo")]
    public class PagCargoNovo : BaseModel
    {
        [Column("cargo")]
        public int Cargo { get; set; }

        [Column("empresa")]
        public string Empresa { get; set; }

        [Column("descricao")]
        public string Descricao { get; set; }

        [Column("cbo")]
        public string Cbo { get; set; }

        [Column("aprendiz")]
        public long? Aprendiz { get; set; }

        [Column("cbo_esocial")]
        public string CboEsocial { get; set; }

        [Column("id_nivel_cargo")]
        public long? IdNivelCargo { get; set; }

        [Column("especial")]
        public long? Especial { get; set; }
    }
}
