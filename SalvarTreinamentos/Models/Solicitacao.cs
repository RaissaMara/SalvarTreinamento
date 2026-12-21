namespace SalvarTreinamentos.Models
{
    public class Solicitacao
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public int ServicoId { get; set; }
        public Servico? Servico { get; set; }
        public string? Mensagem { get; set; }
        public string Status { get; set; } = "Recebida";
        public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;
    }
}
