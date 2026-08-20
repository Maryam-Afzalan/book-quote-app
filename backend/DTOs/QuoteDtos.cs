using System.ComponentModel.DataAnnotations;

namespace BookQuoteApi.DTOs;

public class QuoteDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Author { get; set; }
}

public class UpsertQuoteDto
{
    [Required, MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Author { get; set; }
}
