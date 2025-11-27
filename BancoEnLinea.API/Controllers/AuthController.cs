using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BancoEnLinea.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioBW usuarioBW;
        private readonly IConfiguration configuration;

        public AuthController(IUsuarioBW usuarioBW, IConfiguration configuration)
        {
            this.usuarioBW = usuarioBW;
            this.configuration = configuration;
        }

        public class RegistroUsuarioRequest
        {
            public string Correo { get; set; }
            public string Contrasena { get; set; }
            public string Rol { get; set; }
            public string IdentificacionCliente { get; set; }
        }

        public class LoginRequest
        {
            public string Correo { get; set; }
            public string Contrasena { get; set; }
        }

        [HttpPost("registro")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RegistrarUsuario([FromBody] RegistroUsuarioRequest request)
        {
            if (!Enum.TryParse<RolUsuario>(request.Rol, true, out var rol))
            {
                return BadRequest("Rol inválido");
            }

            var usuario = new Usuario
            {
                Correo = request.Correo,
                Rol = rol
            };

            var resultado = await usuarioBW.RegistrarUsuario(usuario, request.Contrasena, request.IdentificacionCliente);

            if (!resultado)
            {
                return BadRequest("No se pudo registrar el usuario");
            }

            return Ok(true);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = await usuarioBW.Login(request.Correo, request.Contrasena);

            if (usuario == null)
            {
                return Unauthorized();
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.Rol.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new { token = tokenString });
        }
    }
}
