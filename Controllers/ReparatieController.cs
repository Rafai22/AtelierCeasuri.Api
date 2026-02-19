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
    public class ReparatieController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReparatieController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Reparatie
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reparatie>>> GetReparatii()
        {
            return await _context.Reparatii.ToListAsync();
        }

        // GET: api/Reparatie/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Reparatie>> GetReparatie(int id)
        {
            var reparatie = await _context.Reparatii.FindAsync(id);

            if (reparatie == null)
            {
                return NotFound();
            }

            return reparatie;
        }

        // PUT: api/Reparatie/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReparatie(int id, Reparatie reparatie)
        {
            if (id != reparatie.Id)
            {
                return BadRequest();
            }

            _context.Entry(reparatie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReparatieExists(id))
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

        // POST: api/Reparatie
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Reparatie>> PostReparatie(Reparatie reparatie)
        {
            _context.Reparatii.Add(reparatie);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetReparatie", new { id = reparatie.Id }, reparatie);
        }

        // DELETE: api/Reparatie/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReparatie(int id)
        {
            var reparatie = await _context.Reparatii.FindAsync(id);
            if (reparatie == null)
            {
                return NotFound();
            }

            _context.Reparatii.Remove(reparatie);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReparatieExists(int id)
        {
            return _context.Reparatii.Any(e => e.Id == id);
        }
    }
}
