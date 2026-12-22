using Microsoft.AspNetCore.Identity;
using System;

namespace SalvarTreinamentos.Models
{
    // Estrutura reservada. NAO utilizar para login sem ASP.NET Core Identity,
    // hashing seguro de senhas, confirmacao de email e autorizacao por perfis.
    public class Usuario : IdentityUser
    {
        public string NomeExibicao { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    }
}
