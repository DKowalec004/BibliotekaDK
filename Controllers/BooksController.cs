using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaDK.Data;
using BibliotekaDK.Models;
using BibliotekaDK.DTOs;

namespace BibliotekaDK.Controllers;

[ApiController]
[Route("[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BooksController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShowBook>>> GetBooks([FromQuery] int? authorId)
    {
        var query = _context.Books.Include(b => b.Author).AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        return await query
            .Select(b => new ShowBook(b))
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ShowBook>> GetBook(string id)
    {
        // Try to parse ID - if it fails or is out of int range, return NotFound
        if (!long.TryParse(id, out long parsedId) || parsedId > int.MaxValue || parsedId < 1)
        {
            return NotFound();
        }

        var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == (int)parsedId);

        if (book == null)
        {
            return NotFound();
        }

        return new ShowBook(book);
    }

    [HttpPost]
    public async Task<ActionResult<ShowBook>> PostBook(CreateBook inputBook)
    {
        // Validate title
        if (string.IsNullOrEmpty(inputBook.Title))
        {
            return BadRequest(new { error = "Title is required" });
        }

        // Validate year
        if (inputBook.Year < 1)
        {
            return BadRequest(new { error = "Year must be positive" });
        }

        // Check if author exists
        var authorExists = await _context.Authors.AnyAsync(a => a.Id == inputBook.AuthorId);
        if (!authorExists)
        {
            return BadRequest(new { error = "Author not found" });
        }

        var book = new Books
        {
            Title = inputBook.Title,
            Year = inputBook.Year,
            AuthorId = inputBook.AuthorId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Load the author for the response
        await _context.Entry(book).Reference(b => b.Author).LoadAsync();

        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, new ShowBook(book));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutBook(string id, CreateBook inputBook)
    {
        // Try to parse ID - if it fails or is out of int range, return NotFound
        if (!long.TryParse(id, out long parsedId) || parsedId > int.MaxValue || parsedId < 1)
        {
            return NotFound();
        }

        // Check if book exists
        var existingBook = await _context.Books.FindAsync((int)parsedId);
        if (existingBook == null)
        {
            return NotFound();
        }

        // Validate title
        if (string.IsNullOrEmpty(inputBook.Title))
        {
            return BadRequest(new { error = "Title is required" });
        }

        // Validate year
        if (inputBook.Year < 1)
        {
            return BadRequest(new { error = "Year must be positive" });
        }

        // Check if author exists
        var authorExists = await _context.Authors.AnyAsync(a => a.Id == inputBook.AuthorId);
        if (!authorExists)
        {
            return BadRequest(new { error = "Author not found" });
        }

        existingBook.Title = inputBook.Title;
        existingBook.Year = inputBook.Year;
        existingBook.AuthorId = inputBook.AuthorId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/books/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(string id)
    {
        // Try to parse ID - if it fails or is out of int range, return NotFound
        if (!long.TryParse(id, out long parsedId) || parsedId > int.MaxValue || parsedId < 1)
        {
            return NotFound();
        }

        var book = await _context.Books.FindAsync((int)parsedId);
        if (book == null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BookExists(int id)
    {
        return _context.Books.Any(e => e.Id == id);
    }
}

