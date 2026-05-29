using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_funcionario")]
    public class PagFuncionario : BaseModel
    {
        [PrimaryKey("funcionario", false)]
        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("filial")]
        public string Filial { get; set; }

        [Column("cargo")]
        public int? Cargo { get; set; }

        [Column("integracao")]
        public string Integracao { get; set; }

        [Column("tiposalario")]
        public string TipoSalario { get; set; }

        [Column("salario")]
        public decimal? Salario { get; set; }

        [Column("secao")]
        public int? Secao { get; set; }

        [Column("diretoria")]
        public int? Diretoria { get; set; }

        [Column("admissao")]
        public DateTime? Admissao { get; set; }

        [Column("demissao")]
        public string Demissao { get; set; }

        [Column("situacao")]
        public long? Situacao { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("nomepai")]
        public string NomePai { get; set; }

        [Column("nomemae")]
        public string NomeMae { get; set; }

        [Column("pis")]
        public string Pis { get; set; }

        [Column("ctps")]
        public string Ctps { get; set; }

        [Column("ctpsuf")]
        public string CtpsUf { get; set; }

        [Column("banco")]
        public string Banco { get; set; }

        [Column("agencia")]
        public string Agencia { get; set; }

        [Column("conta")]
        public string Conta { get; set; }

        [Column("faixasalarial")]
        public string FaixaSalarial { get; set; }

        [Column("hierarquia")]
        public string Hierarquia { get; set; }

        [Column("sindicato")]
        public string Sindicato { get; set; }

        [Column("tipocontrato")]
        public string TipoContrato { get; set; }

        [Column("opcaofgts")]
        public string OpcaoFgts { get; set; }

        [Column("ctpsemissao")]
        public string CtpsEmissao { get; set; }

        [Column("ctpsvalidade")]
        public string CtpsValidade { get; set; }

        [Column("datarg")]
        public string DataRg { get; set; }

        [Column("emissorrg")]
        public string EmissorRg { get; set; }

        [Column("ufrg")]
        public string UfRg { get; set; }

        [Column("validaderg")]
        public string ValidadeRg { get; set; }

        [Column("conselhoregional")]
        public string ConselhoRegional { get; set; }

        [Column("nconselhoregional")]
        public string NConselhoRegional { get; set; }

        [Column("datanis")]
        public string DataNis { get; set; }

        [Column("tiponis")]
        public string TipoNis { get; set; }

        [Column("anochegada")]
        public string AnoChegada { get; set; }

        [Column("validadevisto")]
        public string ValidadeVisto { get; set; }

        [Column("horasmensais")]
        public string HorasMensais { get; set; }

        [Column("cartaoponto")]
        public string CartaoPonto { get; set; }

        [Column("etapa")]
        public string Etapa { get; set; }

        [Column("prazocontrato")]
        public string PrazoContrato { get; set; }

        [Column("horario")]
        public string Horario { get; set; }

        [Column("horasmensais_1")]
        public string HorasMensais1 { get; set; }

        [Column("tipoempregocaged")]
        public string TipoEmpregoCAGED { get; set; }

        [Column("statusenviocaged")]
        public string StatusEnvioCAGED { get; set; }

        [Column("situacaosindical")]
        public string SituacaoSindical { get; set; }

        [Column("adido")]
        public string Adido { get; set; }

        [Column("corpele")]
        public string CorPele { get; set; }

        [Column("grauinstrucao")]
        public string GrauInstrucao { get; set; }

        [Column("qualificacaoprofissional")]
        public string QualificacaoProfissional { get; set; }

        [Column("tipovisto")]
        public string TipoVisto { get; set; }

        [Column("tituloeleitornumero")]
        public string TituloEleitorNumero { get; set; }

        [Column("tituloeleitorzona")]
        public string TituloEleitorZona { get; set; }

        [Column("tituloeleitorsecao")]
        public string TituloEleitorSecao { get; set; }

        [Column("tituloeleitoruf")]
        public string TituloEleitorUf { get; set; }

        [Column("tituloeleitorcidade")]
        public string TituloEleitorCidade { get; set; }

        [Column("tituloeleitoremissao")]
        public string TituloEleitorEmissao { get; set; }

        [Column("insalubrporc")]
        public string InsalubrPorc { get; set; }

        [Column("periculosidadeporc")]
        public string PericulosidadePorc { get; set; }

        [Column("fichadrt")]
        public string FichaDrt { get; set; }

        [Column("ctpsserie")]
        public string CtpsSerie { get; set; }

        [Column("motivocontratacao")]
        public string MotivoContratacao { get; set; }

        [Column("funcionariosubstituido")]
        public string FuncionarioSubstituido { get; set; }

        [Column("reservista")]
        public string Reservista { get; set; }

        [Column("habilitacao")]
        public string Habilitacao { get; set; }

        [Column("validadehabilitacao")]
        public string ValidadeHabilitacao { get; set; }

        [Column("dataexame")]
        public string DataExame { get; set; }

        [Column("qtddiastrabsemana")]
        public long? QtdDiasTrabSemana { get; set; }

        [Column("piscadastro")]
        public string PisCadastro { get; set; }

        [Column("cartaosus")]
        public string CartaoSus { get; set; }

        [Column("digagencia")]
        public string DigAgencia { get; set; }

        [Column("terceiro")]
        public string Terceiro { get; set; }

        [Column("categoriacnh1")]
        public string CategoriaCnh1 { get; set; }

        [Column("categoriacnh2")]
        public string CategoriaCnh2 { get; set; }

        [Column("ufconselhoregional")]
        public string UfConselhoRegional { get; set; }

        [Column("tipodeficiencia")]
        public string TipoDeficiencia { get; set; }

        [Column("passaportenumero")]
        public string PassaporteNumero { get; set; }

        [Column("passaporteemissor")]
        public string PassaporteEmissor { get; set; }

        [Column("passaporteuf")]
        public string PassaporteUf { get; set; }

        [Column("passaportedataemissao")]
        public string PassaporteDataEmissao { get; set; }

        [Column("passaportedatavalidade")]
        public string PassaporteDataValidade { get; set; }

        [Column("passaportedatachegada")]
        public string PassaporteDataChegada { get; set; }

        [Column("passaportepaisemissao")]
        public string PassaportePaisEmissao { get; set; }

        [Column("nomecpf")]
        public string NomeCpf { get; set; }

        [Column("contatipo")]
        public string ContaTipo { get; set; }
    }
}
