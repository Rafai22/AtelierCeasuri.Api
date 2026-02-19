using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AtelierCeasuri.Api.Data;
using AtelierCeasuri.Api.Modele;
using Microsoft.AspNetCore.Authorization;

namespace AtelierCeasuri.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CeasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CeasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Ceas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ceas>>> GetCeasuri()
        {
            return await _context.Ceasuri.ToListAsync();
        }

        // GET: api/Ceas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ceas>> GetCeas(int id)
        {
            var ceas = await _context.Ceasuri.FindAsync(id);

            if (ceas == null)
            {
                return NotFound();
            }

            return ceas;
        }

        // PUT: api/Ceas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCeas(int id, Ceas ceas)
        {
            if (id != ceas.Id)
            {
                return BadRequest();
            }

            _context.Entry(ceas).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CeasExists(id))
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

        // POST: api/Ceas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Ceas>> PostCeas(Ceas ceas)
        {
            _context.Ceasuri.Add(ceas);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCeas", new { id = ceas.Id }, ceas);
        }

        // DELETE: api/Ceas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCeas(int id)
        {
            var ceas = await _context.Ceasuri.FindAsync(id);
            if (ceas == null)
            {
                return NotFound();
            }

            _context.Ceasuri.Remove(ceas);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CeasExists(int id)
        {
            return _context.Ceasuri.Any(e => e.Id == id);
        }
    }
}
