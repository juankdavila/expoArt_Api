using expoArt_Api.Data;
using expoArt_Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class CarritoController : ControllerBase
{
    private readonly ExpoArtAppContext _context;

    public CarritoController(ExpoArtAppContext context)
    {
        _context = context;
    }

    // ============================================
    // 1. Obtener carrito del usuario (o crearlo)
    // ============================================
    [HttpGet("usuario/{usuarioId}")]
    public async Task<ActionResult<Carrito>> GetCarrito(int usuarioId)
    {
        var carrito = await _context.Carritos
            .Include(c => c.CarritoDetalles)
            .ThenInclude(cd => cd.Obra)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

        if (carrito == null)
        {
            carrito = new Carrito
            {
                UsuarioId = usuarioId,
                FechaCreacion = DateTime.Now
            };

            _context.Carritos.Add(carrito);
            await _context.SaveChangesAsync();
        }

        return carrito;
    }

    // ============================================
    // 2. Vaciar carrito completo
    // ============================================
    [HttpDelete("vaciar/{carritoId}")]
    public async Task<IActionResult> VaciarCarrito(int carritoId)
    {
        var items = _context.CarritoDetalles
            .Where(d => d.CarritoId == carritoId);

        _context.CarritoDetalles.RemoveRange(items);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Carrito vaciado." });
    }
}
