using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_ferias")]
    public class PagFerias : BaseModel
    {
        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("aquis_inicio")]
        public DateTime? AquisInicio { get; set; }

        [Column("aquis_final")]
        public DateTime? AquisFinal { get; set; }

        [Column("gozo_inicio")]
        public DateTime? GozoInicio { get; set; }

        [Column("gozo_final")]
        public DateTime? GozoFinal { get; set; }

        [Column("pendentes")]
        public string Pendentes { get; set; }

        [Column("dias_abono")]
        public string DiasAbono { get; set; }

        [Column("dias_licenca")]
        public long? DiasLicenca { get; set; }

        [Column("atualizacao")]
        public string Atualizacao { get; set; }

        [Column("situacao")]
        public string Situacao { get; set; }

        [Column("parcela")]
        public string Parcela { get; set; }
    }
}
