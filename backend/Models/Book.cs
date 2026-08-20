using System.ComponentModel.DataAnnotations;

namespace BookQuoteApi.Models;

public class Book
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Author { get; set; } = string.Empty;

    public DateTime PublishedDate { get; set; }

    // Owner of the record (each user manages their own books)
    public string UserId { get; set; } = string.Empty;
}
