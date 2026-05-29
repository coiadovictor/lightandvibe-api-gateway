using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_tipo_parcela_ferias")]
    public class PagTipoParcelaFerias : BaseModel
    {
        [Column("id")]
        public string Id { get; set; }

        [Column("descricao")]
        public string Descricao { get; set; }
    }
}
