using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_funcionario_situacao")]
    public class PagFuncionarioSituacao : BaseModel
    {
        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("situacao")]
        public int Situacao { get; set; }

        [Column("data_inicio")]
        public DateTime DataInicio { get; set; }

        [Column("data_fim")]
        public DateTime? DataFim { get; set; }

        [Column("data_ac_doenca")]
        public DateTime? DataAcDoenca { get; set; }

        [Column("horario")]
        public string Horario { get; set; }

        [Column("acidente_tipo")]
        public int? AcidenteTipo { get; set; }

        [Column("acidente_descr")]
        public string AcidenteDescr { get; set; }

        [Column("doenca_tipo")]
        public int? DoencaTipo { get; set; }

        [Column("cid")]
        public int? Cid { get; set; }

        [Column("parte_lesionada")]
        public string ParteLesionada { get; set; }

        [Column("analise_setor")]
        public string AnaliseSetor { get; set; }

        [Column("analise_cipa")]
        public string AnaliseCipa { get; set; }

        [Column("analise_seguranca")]
        public string AnaliseSeguranca { get; set; }

        [Column("analise_medicina")]
        public string AnaliseMedicina { get; set; }

        [Column("causador_lesao")]
        public int? CausadorLesao { get; set; }

        [Column("acidente_local")]
        public int? AcidenteLocal { get; set; }

        [Column("acidente_local_descr")]
        public string AcidenteLocalDescr { get; set; }

        [Column("acidente_local_setor")]
        public int? AcidenteLocalSetor { get; set; }

        [Column("acidente_local_posto")]
        public string AcidenteLocalPosto { get; set; }

        [Column("usuario")]
        public string Usuario { get; set; }

        [Column("inss_especie")]
        public string InssEspecie { get; set; }

        [Column("inss_beneficio")]
        public string InssBeneficio { get; set; }

        [Column("cat_registro")]
        public string CatRegistro { get; set; }

        [Column("cat_data")]
        public DateTime? CatData { get; set; }

        [Column("vencimento_beneficio")]
        public DateTime? VencimentoBeneficio { get; set; }
    }
}
