using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebParcial.Data;
using WebParcial.Models;

namespace WebParcial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        private readonly AppDbContext _db;

        public LibroController(AppDbContext db)
        {
            _db = db;
        }

        // PUNTO 2 - CRUD completo

        // GET: api/Libro
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Libro>>> GetAll()
        {
            var libros = await _db.Libros
                .Include(l => l.Libreria)
                .ToListAsync();
            return Ok(libros);
        }

        // GET: api/Libro/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Libro>> GetById(int id)
        {
            var libro = await _db.Libros
                .Include(l => l.Libreria)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (libro == null)
                return NotFound(new { message = $"Libro con ID {id} no encontrado." });

            return Ok(libro);
        }

        // POST: api/Libro
        [HttpPost]
        public async Task<ActionResult<Libro>> Create([FromBody] Libro libro)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool libreriaExiste = await _db.Librerias.AnyAsync(l => l.Id == libro.LibreriaId);
            if (!libreriaExiste)
                return NotFound(new { message = $"La librería con ID {libro.LibreriaId} no existe." });

            _db.Libros.Add(libro);
            await _db.SaveChangesAsync();

            await _db.Entry(libro).Reference(l => l.Libreria).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = libro.Id }, libro);
        }

        // PUT: api/Libro/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Libro libro)
        {
            if (id != libro.Id)
                return BadRequest(new { message = "El ID de la URL no coincide con el del cuerpo." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool libreriaExiste = await _db.Librerias.AnyAsync(l => l.Id == libro.LibreriaId);
            if (!libreriaExiste)
                return NotFound(new { message = $"La librería con ID {libro.LibreriaId} no existe." });

            _db.Entry(libro).State = EntityState.Modified;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Libros.AnyAsync(l => l.Id == id))
                    return NotFound(new { message = $"Libro con ID {id} no encontrado." });
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Libro/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var libro = await _db.Libros.FindAsync(id);

            if (libro == null)
                return NotFound(new { message = $"Libro con ID {id} no encontrado." });

            _db.Libros.Remove(libro);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // PUNTO 3 - Ordenar libros por nombre
        // GET: api/Libro/ordenados
        [HttpGet("ordenados")]
        public async Task<ActionResult<IEnumerable<Libro>>> GetOrdenadosPorNombre()
        {
            var libros = await _db.Libros
                .Include(l => l.Libreria)
                .OrderBy(l => l.Nombre)
                .ToListAsync();
            return Ok(libros);
        }

        // PUNTO 4 - Mostrar solo los libros físicos
        // GET: api/Libro/fisicos
        [HttpGet("fisicos")]
        public async Task<ActionResult<IEnumerable<Libro>>> GetFisicos()
        {
            var libros = await _db.Libros
                .Include(l => l.Libreria)
                .Where(l => l.Tipo == "fisico")
                .ToListAsync();
            return Ok(libros);
        }

        // PUNTO 5 - Buscar libro por género
        // GET: api/Libro/genero/{genero}
        [HttpGet("genero/{genero}")]
        public async Task<ActionResult<IEnumerable<Libro>>> GetByGenero(string genero)
        {
            var libros = await _db.Libros
                .Include(l => l.Libreria)
                .Where(l => l.Genero.ToLower() == genero.ToLower())
                .ToListAsync();

            return Ok(libros);
        }

        // PUNTO 6 - Un método que solo muestre el nombre del libro
        // GET: api/Libro/nombres
        [HttpGet("nombres")]
        public async Task<ActionResult<IEnumerable<string>>> GetNombres()
        {
            var nombres = await _db.Libros
                .Select(l => l.Nombre)
                .ToListAsync();
            return Ok(nombres);
        }
    }
}
