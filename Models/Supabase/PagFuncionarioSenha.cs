using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace LightAndVibe.ApiGateway.Models.Supabase
{
    [Table("pag_funcionario_senha")]
    public class PagFuncionarioSenha : BaseModel
    {
        [PrimaryKey("funcionario", false)]
        [Column("funcionario")]
        public string Funcionario { get; set; }

        [Column("senha")]
        public string Senha { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
