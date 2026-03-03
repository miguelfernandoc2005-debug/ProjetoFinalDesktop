using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Infrastructure.Entities;

namespace ProjetoFinal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public AuthController(UserManager<ApplicationUser> userManager,
                               RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                return BadRequest("As senhas não conferem");

            var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email };
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Define a role padrão se nenhuma for informada, ou valida a informada
            var roleName = string.IsNullOrWhiteSpace(dto.Role) ? "Admin" : dto.Role;

            // Garante que a Role existe e associa ao usuário
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            }

            await _userManager.AddToRoleAsync(user, roleName);

            return Ok(new { Message = $"Usuário com papel '{roleName}' criado com sucesso" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return Unauthorized("Usuário não encontrado");

            // Validação direta via UserManager (ideal para APIs)
            var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid) return Unauthorized("Senha inválida");

            // Busca as roles do usuário para que o cliente saiba o que ele pode acessar
            var roles = await _userManager.GetRolesAsync(user);

            // Se chegou aqui, login foi bem-sucedido
            return Ok(new 
            { 
                Message = "Login realizado com sucesso", 
                User = user.Email,
                Roles = roles 
            });
        }
    }
}
