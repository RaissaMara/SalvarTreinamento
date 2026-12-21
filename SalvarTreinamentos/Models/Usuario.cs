namespace SalvarTreinamentos.Models
{
    // Estrutura reservada. NAO utilizar para login sem ASP.NET Core Identity,
    // hashing seguro de senhas, confirmacao de email e autorizacao por perfis.
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string NomeExibicao { get; set; } = string.Empty;
    }
}
