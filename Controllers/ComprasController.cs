using System;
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
    public class ComprasController : ControllerBase
    {
        private readonly ExpoArtAppContext _context;

        public ComprasController(ExpoArtAppContext context)
        {
            _context = context;
        }

        // ===========================
        // Obtener todas las compras
        // ===========================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Compra>>> GetCompras()
        {
            return await _context.Compras
                .Include(c => c.Usuario)
                .Include(c => c.CompraDetalles)
                .ThenInclude(cd => cd.Obra)
                .ToListAsync();
        }

        // ========================================
        // Obtener compras de un usuario específico
        // ========================================
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<Compra>>> GetComprasUsuario(int usuarioId)
        {
            var compras = await _context.Compras
                .Where(c => c.UsuarioId == usuarioId)
                .Include(c => c.CompraDetalles)
                .ThenInclude(cd => cd.Obra)
                .ToListAsync();

            if (compras.Count == 0)
                return NotFound(new { mensaje = "No se encontraron compras para este usuario" });

            return compras;
        }

        // ========================================
        // Obtener detalle de una compra específica
        // ========================================
        [HttpGet("{compraId}")]
        public async Task<ActionResult<Compra>> GetCompra(int compraId)
        {
            var compra = await _context.Compras
                .Include(c => c.Usuario)
                .Include(c => c.CompraDetalles)
                .ThenInclude(cd => cd.Obra)
                .FirstOrDefaultAsync(c => c.CompraId == compraId);

            if (compra == null)
                return NotFound(new { mensaje = "Compra no encontrada" });

            return compra;
        }

        // ===========================
        // Finalizar carrito → Compra
        // ===========================
        [HttpPost("finalizar/{usuarioId}")]
        public async Task<IActionResult> FinalizarCompra(int usuarioId)
        {
            // Obtener el carrito con detalles
            var carrito = await _context.Carritos
                .Include(c => c.CarritoDetalles)
                .ThenInclude(cd => cd.Obra)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

            if (carrito == null || carrito.CarritoDetalles.Count == 0)
                return BadRequest(new { mensaje = "No hay items en el carrito" });

            // Crear la compra
            var compra = new Compra
            {
                UsuarioId = usuarioId,
                FechaCompra = DateTime.Now,
                Total = carrito.CarritoDetalles.Sum(cd => (cd.Cantidad ?? 1) * cd.Obra.Precio),
                Estado = "Pendiente"
            };

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            // Crear detalles de compra
            foreach (var item in carrito.CarritoDetalles)
            {
                var detalle = new CompraDetalle
                {
                    CompraId = compra.CompraId,
                    ObraId = item.ObraId,
                    Cantidad = item.Cantidad ?? 1,
                    PrecioUnitario = item.Obra.Precio,
                    Subtotal = (item.Cantidad ?? 1) * item.Obra.Precio
                };
                _context.CompraDetalles.Add(detalle);
            }

            // Vaciar carrito
            _context.CarritoDetalles.RemoveRange(carrito.CarritoDetalles);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Compra finalizada", compraId = compra.CompraId });
        }

        // ===========================
        // Cancelar compra (opcional)
        // ===========================
        [HttpDelete("{compraId}")]
        public async Task<IActionResult> CancelarCompra(int compraId)
        {
            var compra = await _context.Compras
                .Include(c => c.CompraDetalles)
                .FirstOrDefaultAsync(c => c.CompraId == compraId);

            if (compra == null)
                return NotFound(new { mensaje = "Compra no encontrada" });

            // Eliminar detalles primero
            _context.CompraDetalles.RemoveRange(compra.CompraDetalles);
            _context.Compras.Remove(compra);

            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Compra cancelada" });
        }
    }
}
