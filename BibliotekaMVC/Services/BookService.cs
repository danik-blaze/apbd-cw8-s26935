using Microsoft.EntityFrameworkCore;
using BibliotekaMVC.Data;
using BibliotekaMVC.Models;

namespace BibliotekaMVC.Services;

public class BookService : IBookService
{
    private readonly LibraryDbContext _db;

    public BookService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _db.Books
            .Include(b => b.Author)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _db.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Author>> GetAllAuthorsAsync()
    {
        return await _db.Authors.OrderBy(a => a.LastName).ToListAsync();
    }

    public async Task CreateBookAsync(CreateBookViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
            throw new ArgumentException("Tytuł jest wymagany.");

        if (string.IsNullOrWhiteSpace(model.Isbn))
            throw new ArgumentException("ISBN jest wymagany.");

        if (model.PublishedYear <= 1900)
            throw new ArgumentException("Rok wydania musi być większy niż 1900.");

        var book = new Book
        {
            Title = model.Title,
            Isbn = model.Isbn,
            PublishedYear = model.PublishedYear,
            AuthorId = model.AuthorId
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();
    }

    public async Task<BookDetailsViewModel?> GetBookDetailsAsync(int id)
    {
        var book = await _db.Books
            .Include(b => b.Author)
            .Include(b => b.Borrowings)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null) return null;

        return new BookDetailsViewModel
        {
            Book = book,
            Borrowings = book.Borrowings.OrderByDescending(br => br.BorrowedAt).ToList()
        };
    }
}
