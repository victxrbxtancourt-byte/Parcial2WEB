using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebParcial.Data;
using WebParcial.Models;

namespace WebParcial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibreriaController : ControllerBase
    {
        private readonly AppDbContext _db;

        public LibreriaController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/Libreria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Libreria>>> GetAll()
        {
            var librerias = await _db.Librerias.ToListAsync();
            return Ok(librerias);
        }

        // GET: api/Libreria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Libreria>> GetById(int id)
        {
            var libreria = await _db.Librerias.FindAsync(id);

            if (libreria == null)
                return NotFound(new { message = $"Librería con ID {id} no encontrada." });

            return Ok(libreria);
        }
    }
}
