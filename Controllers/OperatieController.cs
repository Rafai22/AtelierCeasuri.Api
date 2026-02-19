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
    public class OperatieController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OperatieController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Operatie
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Operatie>>> GetOperatii()
        {
            return await _context.Operatii.ToListAsync();
        }

        // GET: api/Operatie/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Operatie>> GetOperatie(int id)
        {
            var operatie = await _context.Operatii.FindAsync(id);

            if (operatie == null)
            {
                return NotFound();
            }

            return operatie;
        }

        // PUT: api/Operatie/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOperatie(int id, Operatie operatie)
        {
            if (id != operatie.Id)
            {
                return BadRequest();
            }

            _context.Entry(operatie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OperatieExists(id))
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

        // POST: api/Operatie
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Operatie>> PostOperatie(Operatie operatie)
        {
            _context.Operatii.Add(operatie);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOperatie", new { id = operatie.Id }, operatie);
        }

        // DELETE: api/Operatie/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOperatie(int id)
        {
            var operatie = await _context.Operatii.FindAsync(id);
            if (operatie == null)
            {
                return NotFound();
            }

            _context.Operatii.Remove(operatie);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OperatieExists(int id)
        {
            return _context.Operatii.Any(e => e.Id == id);
        }
    }
}
