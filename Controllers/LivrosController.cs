
using Chapter.API.Data;
using Chapter.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chapter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly ChapterDbContext _context;

    public LivrosController(ChapterDbContext context)
    {
        _context = context;
    }

    // GET: api/livros
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Livro>>> GetLivros()
    {
        var livros = await _context.Livros
            .AsNoTracking()
            .ToListAsync();

        return Ok(livros);
    }

    // GET: api/livros/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Livro>> GetLivro(int id)
    {
        var livro = await _context.Livros.FindAsync(id);

        if (livro == null)
        {
            return NotFound(new
            {
                mensagem = "Livro não encontrado."
            });
        }

        return Ok(livro);
    }

    // POST: api/livros
    [HttpPost]
    public async Task<ActionResult<Livro>> PostLivro(Livro livro)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
        {
            return BadRequest(new
            {
                mensagem = "Título obrigatório."
            });
        }

        livro.Id = 0;

        _context.Livros.Add(livro);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetLivro),
            new { id = livro.Id },
            livro);
    }

    // PUT: api/livros/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutLivro(int id, Livro livro)
    {
        if (id != livro.Id)
        {
            return BadRequest(new
            {
                mensagem = "IDs diferentes."
            });
        }

        if (string.IsNullOrWhiteSpace(livro.Titulo))
        {
            return BadRequest(new
            {
                mensagem = "Título obrigatório."
            });
        }

        _context.Entry(livro).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Livros.AnyAsync(l => l.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/livros/1
    // Exige autenticação JWT
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLivro(int id)
    {
        var livro = await _context.Livros.FindAsync(id);

        if (livro == null)
        {
            return NotFound(new
            {
                mensagem = "Livro não encontrado."
            });
        }

        _context.Livros.Remove(livro);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
