using System.ComponentModel.DataAnnotations;

namespace BibliotekaMVC.Models;

public class Borrowing
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }

    [Required(ErrorMessage = "Imię i nazwisko wypożyczającego jest wymagane")]
    public string BorrowerName { get; set; } = string.Empty;

    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnedAt { get; set; }
}
