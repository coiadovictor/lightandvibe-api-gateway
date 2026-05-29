using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("fat_depto")]
    public class FatDepto : BaseModel
    {
        [PrimaryKey("destinatario", false)]
        [Column("destinatario")]
        public string Destinatario { get; set; }

        [Column("codgeral")]
        public string CodGeral { get; set; }

        [Column("geral")]
        public string Geral { get; set; }

        [Column("codgrupo")]
        public string CodGrupo { get; set; }

        [Column("grupo")]
        public string Grupo { get; set; }

        [Column("codsubgrupo")]
        public string CodSubgrupo { get; set; }

        [Column("subgrupo")]
        public string Subgrupo { get; set; }

        [Column("coddiv")]
        public string CodDiv { get; set; }

        [Column("divisao")]
        public string Divisao { get; set; }

        [Column("codregional")]
        public string CodRegional { get; set; }

        [Column("regional")]
        public string Regional { get; set; }

        [Column("coddist")]
        public string CodDist { get; set; }

        [Column("distrito")]
        public string Distrito { get; set; }

        [Column("codpraca")]
        public string CodPraca { get; set; }

        [Column("praca")]
        public string Praca { get; set; }

        [Column("coddepto")]
        public string CodDepto { get; set; }

        [Column("depto")]
        public string Depto { get; set; }

        [Column("nome")]
        public string Nome { get; set; }

        [Column("endereco")]
        public string Endereco { get; set; }

        [Column("numero")]
        public string Numero { get; set; }

        [Column("complemento")]
        public string Complemento { get; set; }

        [Column("bairro")]
        public string Bairro { get; set; }

        [Column("cidade")]
        public string Cidade { get; set; }

        [Column("estado")]
        public string Estado { get; set; }

        [Column("cep")]
        public string Cep { get; set; }

        [Column("cgccpf")]
        public string CgcCpf { get; set; }

        [Column("inscricaorg")]
        public string InscricaoRg { get; set; }

        [Column("atividade")]
        public string Atividade { get; set; }

        [Column("integracao")]
        public long? Integracao { get; set; }

        [Column("ativosn")]
        public string AtivoSn { get; set; }

        [Column("nomeabreviado")]
        public string NomeAbreviado { get; set; }

        [Column("filialorigem")]
        public string FilialOrigem { get; set; }

        [Column("ativo")]
        public string Ativo { get; set; }

        [Column("responsavel")]
        public string Responsavel { get; set; }

        [Column("gerente")]
        public string Gerente { get; set; }

        [Column("cas")]
        public string Cas { get; set; }

        [Column("funcionarios")]
        public string Funcionarios { get; set; }

        [Column("codcomparat")]
        public string CodComparat { get; set; }

        [Column("comparat")]
        public string Comparat { get; set; }

        [Column("empresaadm")]
        public string EmpresaAdm { get; set; }

        [Column("datainicio")]
        public DateTime? DataInicio { get; set; }

        [Column("tipodepto")]
        public string TipoDepto { get; set; }

        [Column("encerramento")]
        public DateTime? Encerramento { get; set; }

        [Column("filiallivro")]
        public string FilialLivro { get; set; }

        [Column("base")]
        public string Base { get; set; }

        [Column("fone1")]
        public string Fone1 { get; set; }

        [Column("fone2")]
        public string Fone2 { get; set; }

        [Column("fone3")]
        public string Fone3 { get; set; }

        [Column("responsavelfunc")]
        public string ResponsavelFunc { get; set; }

        [Column("responsavelnome")]
        public string ResponsavelNome { get; set; }

        [Column("indusoestoquegeral")]
        public string IndUsoEstoqueGeral { get; set; }

        [Column("calcularetido")]
        public string CalculaRetido { get; set; }

        [Column("logradouro")]
        public string Logradouro { get; set; }

        [Column("centrocusto")]
        public string CentroCusto { get; set; }

        [Column("cnae")]
        public string Cnae { get; set; }

        [Column("basedivisao")]
        public string BaseDivisao { get; set; }
    }
}
