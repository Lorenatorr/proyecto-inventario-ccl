using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Inventario.API.Controllers
{
    // Indicamos que es un controlador de API y definimos la ruta base de acceso
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Inyectamos la configuración para poder leer las variables (como la clave secreta, emisor, etc.) desde appsettings.json
        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

       // Endpoint de tipo POST para iniciar sesión
       [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Validamos usuario y contraseña de forma estricta (simulación para el sistema)
            if (request.Usuario == "admin" && request.Contrasena == "123456")
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                
                // Obtenemos la clave secreta codificada en bytes (con respaldo por defecto)
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "SuperSecretaLlaveMaestraPorDefecto1234");

                // Configuramos los datos, permisos, vigencia y firma del token JWT
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, request.Usuario) }),
                    // Asignamos el emisor y la audiencia requeridos configurados en Program.cs
                    Issuer = _configuration["Jwt:Issuer"],
                    Audience = _configuration["Jwt:Audience"],
                    Expires = DateTime.UtcNow.AddHours(2), // El token durará 2 horas activo
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                // Generamos el token y lo devolvemos serializado
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return Ok(new { Token = tokenHandler.WriteToken(token) });
            }

            // Si las credenciales no coinciden, retornamos un error 401 (No autorizado)
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });
        }
    }

    // Estructura del objeto que esperamos en el cuerpo de la petición (Payload)
    public class LoginRequest
    {
        public string Usuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }
}