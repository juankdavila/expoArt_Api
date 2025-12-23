using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using expoArt_Api.Data;
using expoArt_Api.Models;

namespace expoArt_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraDetallesController : ControllerBase
    {
        private readonly ExpoArtAppContext _context;

        public CompraDetallesController(ExpoArtAppContext context)
        {
            _context = context;
        }

        // =========================================
        // Obtener todos los detalles de todas las compras (solo admin)
        // =========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompraDetalle>>> GetTodosDetalles()
        {
            return await _context.CompraDetalles
                .Include(cd => cd.Compra)
                .Include(cd => cd.Obra)
                .ToListAsync();
        }

        // =========================================
        // Obtener detalles de una compra específica
        // =========================================
        [HttpGet("compra/{compraId}")]
        public async Task<ActionResult<IEnumerable<CompraDetalle>>> GetDetallesPorCompra(int compraId)
        {
            var detalles = await _context.CompraDetalles
                .Where(cd => cd.CompraId == compraId)
                .Include(cd => cd.Obra)
                .ToListAsync();

            if (detalles.Count == 0)
                return NotFound(new { mensaje = "No se encontraron detalles para esta compra" });

            return detalles;
        }

        // =========================================
        // Obtener detalles de todas las compras de un usuario
        // =========================================
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<CompraDetalle>>> GetDetallesPorUsuario(int usuarioId)
        {
            var detalles = await _context.CompraDetalles
                .Include(cd => cd.Compra)
                .Include(cd => cd.Obra)
                .Where(cd => cd.Compra.UsuarioId == usuarioId)
                .ToListAsync();

            if (detalles.Count == 0)
                return NotFound(new { mensaje = "No se encontraron detalles para este usuario" });

            return detalles;
        }
    }
}
