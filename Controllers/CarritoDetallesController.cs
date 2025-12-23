using expoArt_Api.Data;
using expoArt_Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class CarritoDetalleController : ControllerBase
{
    private readonly ExpoArtAppContext _context;

    public CarritoDetalleController(ExpoArtAppContext context)
    {
        _context = context;
    }

    // ============================================
    // 1. Agregar obra al carrito
    // ============================================
    [HttpPost("agregar")]
    public async Task<IActionResult> Agregar(CarritoDetalle detalle)
    {
        // Verificar que el carrito exista
        var carrito = await _context.Carritos.FindAsync(detalle.CarritoId);

        if (carrito == null)
        {
            return BadRequest(new { mensaje = "El carrito no existe." });
        }

        // Verificar si la obra ya está en el carrito
        var existente = await _context.CarritoDetalles
            .FirstOrDefaultAsync(d => d.CarritoId == detalle.CarritoId && d.ObraId == detalle.ObraId);

        if (existente != null)
        {
            existente.Cantidad = (existente.Cantidad ?? 1) + (detalle.Cantidad ?? 1);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Cantidad actualizada." });
        }

        // Agregar nuevo item
        _context.CarritoDetalles.Add(detalle);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Obra agregada al carrito." });
    }

    // ============================================
    // 2. Obtener los items de un carrito
    // ============================================
    [HttpGet("carrito/{carritoId}")]
    public async Task<ActionResult<IEnumerable<CarritoDetalle>>> GetByCarrito(int carritoId)
    {
        var items = await _context.CarritoDetalles
            .Where(cd => cd.CarritoId == carritoId)
            .Include(cd => cd.Obra)
            .ToListAsync();

        return items;
    }

    // ============================================
    // 3. Eliminar un item del carrito
    // ============================================
    [HttpDelete("{detalleId}")]
    public async Task<IActionResult> Eliminar(int detalleId)
    {
        var detalle = await _context.CarritoDetalles.FindAsync(detalleId);

        if (detalle == null)
        {
            return NotFound(new { mensaje = "Item no encontrado." });
        }

        _context.CarritoDetalles.Remove(detalle);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Item eliminado del carrito." });
    }
}
