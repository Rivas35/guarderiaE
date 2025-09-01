using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using guarderia.Data;
using guarderia.Models.Entidades;

namespace guarderia.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuidadoresApiController : ControllerBase
    {
        private readonly DatosDbContext _context;

        public CuidadoresApiController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: api/CuidadoresApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CuidadorModel>>> GetCuidadores()
        {
            return await _context.Cuidadores.ToListAsync();
        }

        // GET: api/CuidadoresApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CuidadorModel>> GetCuidadorModel(int id)
        {
            var cuidadorModel = await _context.Cuidadores.FindAsync(id);

            if (cuidadorModel == null)
            {
                return NotFound();
            }

            return cuidadorModel;
        }

        // PUT: api/CuidadoresApi/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCuidadorModel(int id, CuidadorModel cuidadorModel)
        {
            if (id != cuidadorModel.Id)
            {
                return BadRequest();
            }

            _context.Entry(cuidadorModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CuidadorModelExists(id))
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

        // POST: api/CuidadoresApi
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CuidadorModel>> PostCuidadorModel(CuidadorModel cuidadorModel)
        {
            _context.Cuidadores.Add(cuidadorModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCuidadorModel", new { id = cuidadorModel.Id }, cuidadorModel);
        }

        // DELETE: api/CuidadoresApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCuidadorModel(int id)
        {
            var cuidadorModel = await _context.Cuidadores.FindAsync(id);
            if (cuidadorModel == null)
            {
                return NotFound();
            }

            _context.Cuidadores.Remove(cuidadorModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CuidadorModelExists(int id)
        {
            return _context.Cuidadores.Any(e => e.Id == id);
        }
    }
}
