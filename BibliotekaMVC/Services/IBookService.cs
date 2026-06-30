using BibliotekaMVC.Models;

namespace BibliotekaMVC.Services;

public interface IBookService
{
    Task<List<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task<List<Author>> GetAllAuthorsAsync();
    Task CreateBookAsync(CreateBookViewModel model);
    Task<BookDetailsViewModel?> GetBookDetailsAsync(int id);
}
