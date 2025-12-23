using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace expoArt_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProtectedController : ControllerBase
    {
        [HttpGet("perfil")]
        [Authorize]
        public IActionResult Perfil()
        {
            var usuarioId = User.Claims.FirstOrDefault(c => c.Type == "usuarioId")?.Value;
            var rolId = User.Claims.FirstOrDefault(c => c.Type == "rolId")?.Value;

            return Ok(new
            {
                mensaje = "Acceso autorizado",
                usuario = new
                {
                    id = usuarioId,
                    rol = rolId
                }
            });
        }
    }
}
