using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("fat_destinatario")]
    public class FatDestinatario : BaseModel
    {
        [PrimaryKey("destinatario", false)]
        [Column("destinatario")]
        public string Destinatario { get; set; }

        [Column("nome")]
        public string Nome { get; set; }

        [Column("logradouro")]
        public string Logradouro { get; set; }

        [Column("endereco")]
        public string Endereco { get; set; }

        [Column("numero")]
        public string Numero { get; set; }

        [Column("tipoendereco")]
        public string TipoEndereco { get; set; }

        [Column("complemento")]
        public string Complemento { get; set; }

        [Column("cidade")]
        public string Cidade { get; set; }

        [Column("bairro")]
        public string Bairro { get; set; }

        [Column("estado")]
        public string Estado { get; set; }

        [Column("cep")]
        public string Cep { get; set; }

        [Column("contato")]
        public string Contato { get; set; }

        [Column("loja")]
        public string Loja { get; set; }

        [Column("nomeabreviado")]
        public string NomeAbreviado { get; set; }

        [Column("fisicajuridica")]
        public string FisicaJuridica { get; set; }

        [Column("cgccpf")]
        public string CgcCpf { get; set; }

        [Column("inscricaorg")]
        public string InscricaoRg { get; set; }
    }
}
