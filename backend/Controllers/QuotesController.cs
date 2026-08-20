using System.Security.Claims;
using BookQuoteApi.Data;
using BookQuoteApi.DTOs;
using BookQuoteApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookQuoteApi.Controllers;

[ApiController]
[Route("api/quotes")]
[Authorize]
public class QuotesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public QuotesController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetAll()
    {
        var quotes = await _db.Quotes
            .Where(q => q.UserId == UserId)
            .OrderByDescending(q => q.Id)
            .Select(q => new QuoteDto { Id = q.Id, Text = q.Text, Author = q.Author })
            .ToListAsync();

        return Ok(quotes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<QuoteDto>> GetById(int id)
    {
        var quote = await _db.Quotes.FirstOrDefaultAsync(q => q.Id == id && q.UserId == UserId);
        if (quote == null) return NotFound();

        return Ok(new QuoteDto { Id = quote.Id, Text = quote.Text, Author = quote.Author });
    }

    [HttpPost]
    public async Task<ActionResult<QuoteDto>> Create(UpsertQuoteDto dto)
    {
        var quote = new Quote
        {
            Text = dto.Text,
            Author = dto.Author,
            UserId = UserId,
        };

        _db.Quotes.Add(quote);
        await _db.SaveChangesAsync();

        var result = new QuoteDto { Id = quote.Id, Text = quote.Text, Author = quote.Author };
        return CreatedAtAction(nameof(GetById), new { id = quote.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<QuoteDto>> Update(int id, UpsertQuoteDto dto)
    {
        var quote = await _db.Quotes.FirstOrDefaultAsync(q => q.Id == id && q.UserId == UserId);
        if (quote == null) return NotFound();

        quote.Text = dto.Text;
        quote.Author = dto.Author;

        await _db.SaveChangesAsync();

        return Ok(new QuoteDto { Id = quote.Id, Text = quote.Text, Author = quote.Author });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var quote = await _db.Quotes.FirstOrDefaultAsync(q => q.Id == id && q.UserId == UserId);
        if (quote == null) return NotFound();

        _db.Quotes.Remove(quote);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
