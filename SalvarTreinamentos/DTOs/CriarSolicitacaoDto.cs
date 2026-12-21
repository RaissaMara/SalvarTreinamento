using System.ComponentModel.DataAnnotations;

namespace SalvarTreinamentos.DTOs
{
    public class CriarSolicitacaoDto
    {
        [Required, StringLength(120, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;
        [Required, StringLength(30)]
        public string Telefone { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(160)]
        public string Email { get; set; } = string.Empty;
        [Required, StringLength(110)]
        public string Cidade { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]
        public int ServicoId { get; set; }
        [StringLength(500)]
        public string? Mensagem { get; set; }
        [Range(typeof(bool), "true", "true", ErrorMessage = "O consentimento e obrigatorio.")]
        public bool AceitaPolitica { get; set; }
    }

}
