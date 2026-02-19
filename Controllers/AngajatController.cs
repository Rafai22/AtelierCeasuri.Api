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
    public class AngajatController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AngajatController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Angajat
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Angajat>>> GetAngajati()
        {
            return await _context.Angajati.ToListAsync();
        }

        // GET: api/Angajat/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Angajat>> GetAngajat(int id)
        {
            var angajat = await _context.Angajati.FindAsync(id);

            if (angajat == null)
            {
                return NotFound();
            }

            return angajat;
        }

        // PUT: api/Angajat/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAngajat(int id, Angajat angajat)
        {
            if (id != angajat.Id)
            {
                return BadRequest();
            }

            _context.Entry(angajat).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AngajatExists(id))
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

        // POST: api/Angajat
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Angajat>> PostAngajat(Angajat angajat)
        {
            _context.Angajati.Add(angajat);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAngajat", new { id = angajat.Id }, angajat);
        }

        // DELETE: api/Angajat/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAngajat(int id)
        {
            var angajat = await _context.Angajati.FindAsync(id);
            if (angajat == null)
            {
                return NotFound();
            }

            _context.Angajati.Remove(angajat);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AngajatExists(int id)
        {
            return _context.Angajati.Any(e => e.Id == id);
        }
    }
}
