namespace SalvarTreinamentos.Models
{
    public class Profissional
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Profissao { get; set; } = string.Empty;
        public string? RegistroProfissional { get; set; }
        public string? Mensagem { get; set; }
        public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;
    }
}
