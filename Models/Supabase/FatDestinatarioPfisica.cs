using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("fat_destinatario_pfisica")]
    public class FatDestinatarioPfisica : BaseModel
    {
        [PrimaryKey("destinatario", false)]
        [Column("destinatario")]
        public string Destinatario { get; set; }

        [Column("sexo")]
        public string Sexo { get; set; }

        [Column("estadonacionalidade")]
        public string EstadoNacionalidade { get; set; }

        [Column("cidadenaturalidade")]
        public string CidadeNaturalidade { get; set; }

        [Column("estadonaturalidade")]
        public string EstadoNaturalidade { get; set; }

        [Column("estadocivil")]
        public string EstadoCivil { get; set; }

        [Column("estadocivildata")]
        public string EstadoCivilData { get; set; }

        [Column("escolaridade")]
        public string Escolaridade { get; set; }

        [Column("datanascimento")]
        public string DataNascimento { get; set; }

        [Column("dataatualizacao")]
        public DateTime? DataAtualizacao { get; set; }

        [Column("dependentes")]
        public string Dependentes { get; set; }

        [Column("ascendencia")]
        public string Ascendencia { get; set; }
    }
}
