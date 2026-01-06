using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaDK.Data;
using BibliotekaDK.Models;
using BibliotekaDK.DTOs;

namespace BibliotekaDK.Controllers;

[ApiController]
[Route("[controller]")]
public class CopiesController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public CopiesController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShowCopy>>> GetCopies()
    {
        return await _context.Copies
            .Select(c => new ShowCopy(c))
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ShowCopy>> GetCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);

        if (copy == null)
        {
            return NotFound();
        }

        return new ShowCopy(copy);
    }

    [HttpPost]
    public async Task<ActionResult<Copy>> PostCopy(CreateCopy inputCopy)
    {
        var copy = new Copy
        {
            BookId = inputCopy.BookId
        };

        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copy);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCopy(int id, CreateCopy inputCopy)
    {
        if (id != inputCopy.Id)
        {
            return BadRequest();
        }

        var copy = new Copy
        {
            Id = id,
            BookId = inputCopy.BookId
        };

        _context.Entry(copy).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CopyExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/copies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy == null)
        {
            return NotFound();
        }

        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CopyExists(int id)
    {
        return _context.Copies.Any(e => e.Id == id);
    }
}

