using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaginaWeb_Backend.Data;
using PaginaWeb_Backend.Modelo;

namespace ControladorMCApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibroesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Libroes  Index
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Libro>>> GetLibros()
        {
            return await _context.Libros.ToListAsync();
        }

        // GET: api/Libroes/5 Details
        [HttpGet("{id}")]
        public async Task<ActionResult<Libro>> GetLibro(long id)
        {
            var libro = await _context.Libros.FindAsync(id);

            if (libro == null)
            {
                return NotFound();
            }

            return libro;
        }
        [HttpGet("Cantidad")]
        public async Task<ActionResult<long>> GetNLibros()
        {
            
                var libros = await _context.Libros.ToListAsync();



                return libros.LongCount();
            
            
        }

        // PUT: api/Libroes/5 Modificar
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLibro(long id, Libro libro)
        {
            if (id != libro.Id)
            {
                return BadRequest();
            }

            _context.Entry(libro).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LibroExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Libroes Crear
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<string>> PostLibro(Libro libro)
        {
            try
            {
                _context.Libros.Add(libro);
                await _context.SaveChangesAsync();

                return Ok("Creado");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        // DELETE: api/Libroes/5 Eliminar
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibro(long id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null)
            {
                return NotFound();
            }

            _context.Libros.Remove(libro);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LibroExists(long id)
        {
            return _context.Libros.Any(e => e.Id == id);
        }
    }
}
