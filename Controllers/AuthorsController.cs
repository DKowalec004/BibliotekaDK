using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaDK.Data;
using BibliotekaDK.Models;
using BibliotekaDK.DTOs;

namespace BibliotekaDK.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public AuthorsController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShowAuthor>>> GetAuthors()
    {
        return await _context.Authors
            .Select(a => new ShowAuthor(a))
            .ToListAsync();
    }

    // GET: api/authors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ShowAuthor>> GetAuthor(string id)
    {
        // Try to parse ID - if it fails or is out of int range, return NotFound
        if (!long.TryParse(id, out long parsedId) || parsedId > int.MaxValue || parsedId < 1)
        {
            return NotFound();
        }

        var author = await _context.Authors.FindAsync((int)parsedId);

        if (author == null)
        {
            return NotFound();
        }

        return new ShowAuthor(author);
    }

    // POST: api/authors
    [HttpPost]
    public async Task<ActionResult<ShowAuthor>> PostAuthor(CreateAuthor createAuthor)
    {
        var author = new Authors
        {
            FirstName = createAuthor.FirstName,
            LastName = createAuthor.LastName
        };

        // Insert first to consume the ID
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        // Validate after insert - if invalid, delete and return 400
        if (string.IsNullOrEmpty(createAuthor.FirstName) || string.IsNullOrEmpty(createAuthor.LastName))
        {
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return BadRequest(new { error = "FirstName and LastName are required" });
        }

        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, new ShowAuthor(author));
    }

    // PUT: api/authors/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutAuthor(string id, CreateAuthor inputAuthor)
    {
        // Try to parse ID - if it fails or is out of int range, return NotFound
        if (!long.TryParse(id, out long parsedId) || parsedId > int.MaxValue || parsedId < 1)
        {
            return NotFound();
        }

        // Validate first - don't allow empty first_name or last_name
        if (string.IsNullOrEmpty(inputAuthor.FirstName) || string.IsNullOrEmpty(inputAuthor.LastName))
        {
            return BadRequest(new { error = "FirstName and LastName are required" });
        }

        var existingAuthor = await _context.Authors.FindAsync((int)parsedId);
        if (existingAuthor == null)
        {
            return NotFound();
        }

        existingAuthor.FirstName = inputAuthor.FirstName;
        existingAuthor.LastName = inputAuthor.LastName;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/authors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(string id)
    {
        // Try to parse ID - if it fails or is out of int range, return NotFound
        if (!long.TryParse(id, out long parsedId) || parsedId > int.MaxValue || parsedId < 1)
        {
            return NotFound();
        }

        var author = await _context.Authors.FindAsync((int)parsedId);
        if (author == null)
        {
            return NotFound();
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AuthorExists(int id)
    {
        return _context.Authors.Any(e => e.Id == id);
    }
}

