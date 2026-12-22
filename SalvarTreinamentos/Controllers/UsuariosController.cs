using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalvarTreinamentos.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SalvarTreinamentos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly UserManager<Usuario> _userManager;

        public UsuariosController(UserManager<Usuario> userManager)
        {
            _userManager = userManager;
        }

        // GET: api/usuarios/perfil
        [HttpGet("perfil")]
        public async Task<IActionResult> ObterPerfil()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return Unauthorized();

            return Ok(new
            {
                usuario.Id,
                usuario.NomeExibicao,
                usuario.Email,
                usuario.DataCadastro
            });
        }

        // PUT: api/usuarios/perfil
        [HttpPut("perfil")]
        public async Task<IActionResult> AtualizarPerfil(
            [FromBody] AtualizarPerfilDto dados)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return Unauthorized();

            usuario.NomeExibicao = dados.NomeExibicao.Trim();

            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                return BadRequest(resultado.Errors);
            }

            return Ok(new
            {
                mensagem = "Perfil atualizado com sucesso.",
                usuario.Id,
                usuario.NomeExibicao
            });
        }

        // GET: api/usuarios/total
        [HttpGet("total")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ContarUsuarios()
        {
            var total = await _userManager.GetUsersInRoleAsync(
                "Administrador");

            return Ok(new
            {
                totalAdministradores = total.Count
            });
        }
    }

    public class AtualizarPerfilDto
    {
        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string NomeExibicao { get; set; } = string.Empty;
    }
}
