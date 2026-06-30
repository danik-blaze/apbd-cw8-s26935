using Microsoft.EntityFrameworkCore;
using BibliotekaMVC.Data;
using BibliotekaMVC.Models;

namespace BibliotekaMVC.Services;

public interface IAuthorService
{
    Task<List<Author>> GetAllAuthorsAsync();
}

public class AuthorService : IAuthorService
{
    private readonly LibraryDbContext _db;

    public AuthorService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<List<Author>> GetAllAuthorsAsync()
    {
        return await _db.Authors
            .Include(a => a.Books)
            .OrderBy(a => a.LastName)
            .ToListAsync();
    }
}
