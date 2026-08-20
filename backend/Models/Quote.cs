using System.ComponentModel.DataAnnotations;

namespace BookQuoteApi.Models;

public class Quote
{
    public int Id { get; set; }

    [Required, MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Author { get; set; }

    // Owner of the record (each user has their own quote list)
    public string UserId { get; set; } = string.Empty;
}
