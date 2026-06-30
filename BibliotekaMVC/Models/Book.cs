using System.ComponentModel.DataAnnotations;

namespace BibliotekaMVC.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tytuł jest wymagany")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN jest wymagany")]
    public string Isbn { get; set; } = string.Empty;

    [Range(1901, 2100, ErrorMessage = "Rok wydania musi być większy niż 1900")]
    public int PublishedYear { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    public List<Borrowing> Borrowings { get; set; } = new();
}
