using System.Security.Claims;
using BookQuoteApi.Data;
using BookQuoteApi.DTOs;
using BookQuoteApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookQuoteApi.Controllers;

[ApiController]
[Route("api/books")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public BooksController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
    {
        var books = await _db.Books
            .Where(b => b.UserId == UserId)
            .OrderByDescending(b => b.Id)
            .Select(b => new BookDto { Id = b.Id, Title = b.Title, Author = b.Author, PublishedDate = b.PublishedDate })
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && b.UserId == UserId);
        if (book == null) return NotFound();

        return Ok(new BookDto { Id = book.Id, Title = book.Title, Author = book.Author, PublishedDate = book.PublishedDate });
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(UpsertBookDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            PublishedDate = dto.PublishedDate,
            UserId = UserId,
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        var result = new BookDto { Id = book.Id, Title = book.Title, Author = book.Author, PublishedDate = book.PublishedDate };
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDto>> Update(int id, UpsertBookDto dto)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && b.UserId == UserId);
        if (book == null) return NotFound();

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.PublishedDate = dto.PublishedDate;

        await _db.SaveChangesAsync();

        return Ok(new BookDto { Id = book.Id, Title = book.Title, Author = book.Author, PublishedDate = book.PublishedDate });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && b.UserId == UserId);
        if (book == null) return NotFound();

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
