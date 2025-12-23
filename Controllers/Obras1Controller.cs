using expoArt_Api.Data;
using expoArt_Api.DTO;
using expoArt_Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace expoArt_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Obras1Controller : ControllerBase
    {
        private readonly ExpoArtAppContext _context;

        public Obras1Controller(ExpoArtAppContext context)
        {
            _context = context;
        }

        // =========================
        // OBRAS PUBLICAS (APROBADAS)
        // =========================

        // GET: api/Obras1
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Obra>>> GetObras([FromQuery] int pagina = 1, [FromQuery] int recordsPorPagina = 10)
        {
            var obrasQuery = _context.Obras
        .Where(o => o.Estado_Obra == 1)
        .OrderByDescending(o => o.FechaPublicacion);

            var obras = await obrasQuery
                .Skip((pagina - 1) * recordsPorPagina)
                .Take(recordsPorPagina)
                .ToListAsync();

            return obras;
        }

        // GET: api/Obras1/destacadas  (HOME)
        [AllowAnonymous]
        [HttpGet("destacadas")]
        public async Task<ActionResult<IEnumerable<Obra>>> GetObrasDestacadas()
        {
            return await _context.Obras
                .Where(o => o.Estado_Obra == 1 && o.Destacada)
                .OrderByDescending(o => o.FechaPublicacion)
                .ToListAsync();
        }

        // GET: api/Obras1/galeria
        [AllowAnonymous]
        [HttpGet("galeria")]
        public async Task<ActionResult<IEnumerable<Obra>>> GetGaleria()
        {
            return await _context.Obras
                .Where(o => o.Estado_Obra == 1 && !o.Destacada)
                .OrderByDescending(o => o.FechaPublicacion)
                .ToListAsync();
        }

        // =========================
        // PANEL ADMIN
        // =========================

        // GET: api/Obras1/admin
        [Authorize(Roles = "1")]
        [HttpGet("admin")]
        public async Task<ActionResult<IEnumerable<ObraDTO>>> GetObrasAdmin()
        {
            var obras = await _context.Obras
                .Include(o => o.Usuario)
                .Include(o => o.Categoria)
                .OrderByDescending(o => o.FechaPublicacion)
                .Select(o => new ObraDTO
                {
                    ObraId = o.ObraId,
                    Titulo = o.Titulo,
                    Imagen = o.Imagen,
                    Estado_Obra = o.Estado_Obra,
                    Destacada = o.Destacada,
                    FechaPublicacion = o.FechaPublicacion,
                    NombreUsuario = o.Usuario!.Nombre,
                    NombreCategoria = o.Categoria!.Nombre
                })
                .ToListAsync();

            return Ok(obras);
        }

        // =========================
        // DETALLE OBRA
        // =========================

        // GET: api/Obras1/5
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<Obra>> GetObra(int id)
        {
            var obra = await _context.Obras.FindAsync(id);
            if (obra == null) return NotFound();
            return obra;
        }

        // =========================
        // OBRAS POR USUARIO
        // =========================

        // GET: api/Obras1/usuario/5
        [Authorize(Roles = "1,2")]
        [HttpGet("usuario/{id}")]
        public async Task<ActionResult<IEnumerable<Obra>>> GetObrasPorUsuario(int id)
        {
            var obras = await _context.Obras
                .Where(o => o.UsuarioId == id)
                .ToListAsync();

            if (!obras.Any()) return NotFound();
            return obras;
        }

        // =========================
        // CREAR OBRA
        // =========================

        // POST: api/Obras1
        [Authorize(Roles = "1,2")]
        [HttpPost]
        public async Task<ActionResult<Obra>> PostObra(Obra obra)
        {
            var userId = int.Parse(User.FindFirst("usuarioId")!.Value);
            obra.UsuarioId = userId;
            obra.FechaPublicacion = DateTime.Now;
            obra.Estado_Obra = 0;      // Pendiente
            obra.Destacada = false;   // No destacada

            _context.Obras.Add(obra);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetObra), new { id = obra.ObraId }, obra);
        }

        // =========================
        // EDITAR OBRA
        // =========================

        // PUT: api/Obras1/5
        [Authorize(Roles = "1,2")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutObra(int id, Obra obra)
        {
            if (id != obra.ObraId) return BadRequest();

            var obraDb = await _context.Obras.FindAsync(id);
            if (obraDb == null) return NotFound();

            var userId = int.Parse(User.FindFirst("usuarioId")!.Value);
            var rolId = int.Parse(User.FindFirst("rolId")!.Value);

            if (rolId == 2 && obraDb.UsuarioId != userId)
                return Forbid();

            obraDb.Titulo = obra.Titulo;
            obraDb.Descripcion = obra.Descripcion;
            obraDb.Imagen = obra.Imagen;
            obraDb.Precio = obra.Precio;
            obraDb.CategoriaId = obra.CategoriaId;

            await _context.SaveChangesAsync();
            return Ok(obraDb);
        }

        // =========================
        // ADMIN: CAMBIAR ESTADO
        // =========================

        // PATCH: api/Obras1/5/estado
        [Authorize(Roles = "1")]
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] EstadoDTO estadoDto)
        {
            var obra = await _context.Obras.FindAsync(id);
            if (obra == null) return NotFound();

            obra.Estado_Obra = estadoDto.NuevoEstado;

            // Si se aprueba y no tiene fecha de publicación, asignarla
            if (estadoDto.NuevoEstado == 1 && obra.FechaPublicacion == null)
            {
                obra.FechaPublicacion = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }


        // =========================
        // ADMIN: DESTACAR OBRA
        // =========================

        // PATCH: api/Obras1/5/destacada
        [Authorize(Roles = "1")]
        [HttpPatch("{id}/destacada")]
        public async Task<IActionResult> CambiarDestacada(int id, [FromBody] DestacadaDTO destacadaDto)
        {
            var obra = await _context.Obras.FindAsync(id);
            if (obra == null) return NotFound();

            obra.Destacada = destacadaDto.Destacada;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // =========================
        // ELIMINAR OBRA
        // =========================

        // DELETE: api/Obras1/5
        [Authorize(Roles = "1,2")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteObra(int id)
        {
            var obra = await _context.Obras.FindAsync(id);
            if (obra == null) return NotFound();

            var userId = int.Parse(User.FindFirst("usuarioId")!.Value);
            var rolId = int.Parse(User.FindFirst("rolId")!.Value);

            if (rolId == 2 && obra.UsuarioId != userId)
                return Forbid();

            _context.Obras.Remove(obra);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
