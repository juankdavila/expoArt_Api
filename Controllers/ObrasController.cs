using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using expoArt_Api.Data;
using expoArt_Api.Models;

namespace expoArt_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObrasController : ControllerBase
    {
        private readonly ExpoArtAppContext _context;

        public ObrasController(ExpoArtAppContext context)
        {
            _context = context;
        }

        // ================================
        // PUBLICO — CUALQUIERA PUEDE VER
        // ================================

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Obra>>> GetObras()
        {
            return await _context.Obras.ToListAsync();
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<Obra>> GetObra(int id)
        {
            var obra = await _context.Obras.FindAsync(id);

            if (obra == null)
                return NotFound();

            return obra;
        }

        // ================================
        // CREAR — SOLO ESTUDIANTE Y ADMIN
        // ================================

        [Authorize(Roles = "2,1")]  // 2 = estudiante, 1 = admin
        [HttpPost]
        public async Task<ActionResult<Obra>> PostObra(Obra obra)
        {
            // El usuario creador será el dueño de la obra
            var userId = int.Parse(User.FindFirst("usuarioId").Value);
            obra.UsuarioId = userId;
            obra.FechaPublicacion = DateTime.Now;

            obra.Estado_Obras = 0;

            _context.Obras.Add(obra);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetObra), new { id = obra.ObraId }, obra);
        }

        // ================================
        // EDITAR — ESTUDIANTE: solo su obra
        //            ADMIN: todas
        // ================================

        [Authorize(Roles = "2,1")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutObra(int id, Obra obra)
        {
            if (id != obra.ObraId)
                return BadRequest("ID inválido.");

            var obraDb = await _context.Obras.FindAsync(id);
            if (obraDb == null)
                return NotFound("Obra no encontrada.");

            var userId = int.Parse(User.FindFirst("usuarioId").Value);
            var rolId = int.Parse(User.FindFirst("rolId").Value);

            // Si es estudiante, solo puede editar sus propias obras
            if (rolId == 2 && obraDb.UsuarioId != userId)
                return Forbid("No puedes editar una obra que no te pertenece.");

            // Actualizamos manualmente campos permitidos
            obraDb.Titulo = obra.Titulo;
            obraDb.Descripcion = obra.Descripcion;
            obraDb.Imagen = obra.Imagen;
            obraDb.Precio = obra.Precio;
            obraDb.CategoriaId = obra.CategoriaId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ================================
        // ELIMINAR — MISMA REGLA DEL PUT
        // ================================

        [Authorize(Roles = "2,1")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteObra(int id)
        {
            var obra = await _context.Obras.FindAsync(id);
            if (obra == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst("usuarioId").Value);
            var rolId = int.Parse(User.FindFirst("rolId").Value);

            if (rolId == 2 && obra.UsuarioId != userId)
                return Forbid("No puedes eliminar una obra que no te pertenece.");

            _context.Obras.Remove(obra);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ObraExists(int id)
        {
            return _context.Obras.Any(e => e.ObraId == id);
        }
        // ================================
        // OBRAS POR CATEGORÍA (PÚBLICO)
        // ================================
        [AllowAnonymous]
        [HttpGet("categoria/{slug}")]
        public async Task<IActionResult> GetObrasPorCategoria(string slug)
        {
            var categoria = await _context.Categorias
                .Include(c => c.Obras)
                .FirstOrDefaultAsync(c => c.Slug == slug);

            if (categoria == null)
                return NotFound("Categoría no encontrada");

            return Ok(categoria.Obras);
        }

    }
}
