using expoArt_Api.Data;
using expoArt_Api.Models;
using expoArt_Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Tar;

namespace expoArt_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ExpoArtAppContext _context;
        private readonly TokenService _tokenService;
        private readonly string _claveAdmin;

        public AuthController(ExpoArtAppContext context, TokenService tokenService, IConfiguration config)
        {
            _context = context;
            _tokenService = tokenService;
            _claveAdmin = config["AdminSettings:ClaveAdmin"];
        }

        // ========== LOGIN ==========

        [HttpPost("login")]
        public IActionResult Login([FromBody] Login data)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == data.Email && u.Estado == true);

            if (usuario == null)
                return Unauthorized("Usuario no encontrado.");

            bool passwordCorrecta = BCrypt.Net.BCrypt.Verify(data.Contrasena, usuario.Contrasena);

            if (!passwordCorrecta)
                return Unauthorized("Contraseña incorrecta.");

            var token = _tokenService.GenerarToken(usuario.UsuarioId, usuario.RolId);

            return Ok(new
            {
                token,
                usuarioId = usuario.UsuarioId,
                nombre = usuario.Nombre,
                email = usuario.Email,
                rol = usuario.RolId
            });
        }

        // ========== REGISTER ==========

        [HttpPost("register")]
        public IActionResult Register([FromBody] Register data)
        {
            if (string.IsNullOrWhiteSpace(data.Email))
                return BadRequest("El email es obligatorio.");

            if (string.IsNullOrWhiteSpace(data.Nombre))
                return BadRequest("El nombre artístico es obligatorio.");

            if (string.IsNullOrWhiteSpace(data.Contrasena) || data.Contrasena.Length < 6)
                return BadRequest("La contraseña debe tener al menos 6 caracteres.");


            int rolAsignado = 3;

            if (data.Email.EndsWith("@bellasartes.edu.ec"))
                rolAsignado = 2;

            if (!string.IsNullOrEmpty(data.ClaveAdmin) && data.ClaveAdmin == _claveAdmin)
                rolAsignado = 1;

            var nuevoUsuario = new Usuario
            {
                Nombre = data.Nombre,
                Email = data.Email,
                Contrasena = BCrypt.Net.BCrypt.HashPassword(data.Contrasena),
                RolId = rolAsignado,
                FechaRegistro = DateTime.Now,
                Estado = true
            };

            _context.Usuarios.Add(nuevoUsuario);
            _context.SaveChanges();

            return Ok(new { mensaje = "Registro exitoso" });
        }

    }
}
