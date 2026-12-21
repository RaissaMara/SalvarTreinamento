using System.ComponentModel.DataAnnotations;

namespace SalvarTreinamentos.DTOs
{
    public class CadastroProfissionalDto
    {
        [Required, StringLength(120, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;
        [Required, StringLength(30)]
        public string Telefone { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(160)]
        public string Email { get; set; } = string.Empty;
        [Required, StringLength(110)]
        public string Cidade { get; set; } = string.Empty;
        [Required, StringLength(90)]
        public string Profissao { get; set; } = string.Empty;
        [StringLength(80)]
        public string? RegistroProfissional { get; set; }
        [StringLength(500)]
        public string? Mensagem { get; set; }
        [Range(typeof(bool), "true", "true", ErrorMessage = "O consentimento e obrigatorio.")]
        public bool AceitaPolitica { get; set; }
    }
}
