using a.Model;
using a.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace a.Controllers
{
    public class CardapioController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CardapioController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet("get")]
        public async Task<ActionResult> get(int id)
        {
            var prato = await _context.Cardapio.FindAsync(id);
            if (prato == null)
            {
                return NotFound();
            }
            return Ok(prato);
        }

        [HttpPost("post")]
        public async Task<ActionResult> post([FromBody] ApiMode model)
        {

            if (model.prato == null || string.IsNullOrEmpty(model.prato))
            {
                return BadRequest("Modelo inválido.");
            }
            if (model.prato == "queijo") return BadRequest("Modelo inválido.");


            await _context.Cardapio.AddAsync(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(post), new { id = model.Id }, model);
        }

        [HttpDelete]
        public async Task<IActionResult> delete(int id)
        {
            var delete = await _context.Cardapio.FindAsync(id);
            if (delete == null)
            {
                return BadRequest("erro ao achar");
            }
            _context.Cardapio.Remove(delete);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> put(int id, [FromBody] ApiMode model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

