using Microsoft.EntityFrameworkCore;
using BibliotekaMVC.Data;
using BibliotekaMVC.Models;

namespace BibliotekaMVC.Services;

public class BorrowingService : IBorrowingService
{
    private readonly LibraryDbContext _db;

    public BorrowingService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<CreateBorrowingViewModel?> GetCreateViewModelAsync(int bookId)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book == null) return null;

        return new CreateBorrowingViewModel
        {
            BookId = book.Id,
            BookTitle = book.Title
        };
    }

    public async Task CreateBorrowingAsync(CreateBorrowingViewModel model)
    {
        var book = await _db.Books.FindAsync(model.BookId);
        if (book == null)
            throw new InvalidOperationException($"Książka o id {model.BookId} nie istnieje.");

        if (string.IsNullOrWhiteSpace(model.BorrowerName))
            throw new ArgumentException("Imię i nazwisko wypożyczającego jest wymagane.");

        var borrowing = new Borrowing
        {
            BookId = model.BookId,
            BorrowerName = model.BorrowerName,
            BorrowedAt = DateTime.UtcNow
        };

        _db.Borrowings.Add(borrowing);
        await _db.SaveChangesAsync();
    }
}
