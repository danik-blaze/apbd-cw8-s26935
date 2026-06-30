using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BibliotekaMVC.Models;

public class CreateBookViewModel
{
    [Required(ErrorMessage = "Tytuł jest wymagany")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN jest wymagany")]
    public string Isbn { get; set; } = string.Empty;

    [Range(1901, 2100, ErrorMessage = "Rok wydania musi być większy niż 1900")]
    public int PublishedYear { get; set; } = DateTime.Now.Year;

    [Range(1, int.MaxValue, ErrorMessage = "Wybierz autora")]
    public int AuthorId { get; set; }

    public List<SelectListItem> Authors { get; set; } = new();
}

public class CreateBorrowingViewModel
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Imię i nazwisko wypożyczającego jest wymagane")]
    public string BorrowerName { get; set; } = string.Empty;
}

public class BookDetailsViewModel
{
    public Book Book { get; set; } = null!;
    public List<Borrowing> Borrowings { get; set; } = new();
}
