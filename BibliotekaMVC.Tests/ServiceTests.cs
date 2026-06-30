using Microsoft.EntityFrameworkCore;
using BibliotekaMVC.Data;
using BibliotekaMVC.Models;
using BibliotekaMVC.Services;
using Xunit;

namespace BibliotekaMVC.Tests;

public class BookServiceTests
{
    private LibraryDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new LibraryDbContext(opts);
    }

    [Fact]
    public async Task GetAllBooks_ShouldReturnAllBooks()
    {
        using var db = CreateDb("GetAllBooks");
        db.Authors.Add(new Author { Id = 1, FirstName = "Adam", LastName = "Mickiewicz" });
        db.Books.Add(new Book { Id = 1, Title = "Pan Tadeusz", Isbn = "123", PublishedYear = 1834, AuthorId = 1 });
        db.Books.Add(new Book { Id = 2, Title = "Dziady", Isbn = "456", PublishedYear = 1823, AuthorId = 1 });
        await db.SaveChangesAsync();

        var service = new BookService(db);
        var result = await service.GetAllBooksAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task CreateBook_ValidData_ShouldPersistBook()
    {
        using var db = CreateDb("CreateBook");
        db.Authors.Add(new Author { Id = 1, FirstName = "Bolesław", LastName = "Prus" });
        await db.SaveChangesAsync();

        var service = new BookService(db);
        var model = new CreateBookViewModel
        {
            Title = "Lalka",
            Isbn = "978-83-00-00000-0",
            PublishedYear = 1890,
            AuthorId = 1
        };

        await service.CreateBookAsync(model);

        Assert.Equal(1, await db.Books.CountAsync());
        Assert.Equal("Lalka", (await db.Books.FirstAsync()).Title);
    }

    [Fact]
    public async Task CreateBook_EmptyTitle_ShouldThrow()
    {
        using var db = CreateDb("EmptyTitle");
        var service = new BookService(db);

        var model = new CreateBookViewModel
        {
            Title = "",
            Isbn = "123",
            PublishedYear = 2000,
            AuthorId = 1
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateBookAsync(model));
    }

    [Fact]
    public async Task GetBookDetails_ShouldIncludeBorrowings()
    {
        using var db = CreateDb("BookDetails");
        db.Authors.Add(new Author { Id = 1, FirstName = "H", LastName = "S" });
        db.Books.Add(new Book { Id = 1, Title = "Quo Vadis", Isbn = "999", PublishedYear = 1896, AuthorId = 1 });
        db.Borrowings.Add(new Borrowing { Id = 1, BookId = 1, BorrowerName = "Jan Kowalski", BorrowedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var service = new BookService(db);
        var result = await service.GetBookDetailsAsync(1);

        Assert.NotNull(result);
        Assert.Single(result.Borrowings);
        Assert.Equal("Jan Kowalski", result.Borrowings[0].BorrowerName);
    }
}

public class BorrowingServiceTests
{
    private LibraryDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new LibraryDbContext(opts);
    }

    [Fact]
    public async Task CreateBorrowing_NonExistingBook_ShouldThrow()
    {
        using var db = CreateDb("BorrowNonExisting");
        var service = new BorrowingService(db);

        var model = new CreateBorrowingViewModel
        {
            BookId = 999,
            BorrowerName = "Jan Kowalski"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBorrowingAsync(model));
    }

    [Fact]
    public async Task CreateBorrowing_ValidData_ShouldPersist()
    {
        using var db = CreateDb("BorrowValid");
        db.Authors.Add(new Author { Id = 1, FirstName = "A", LastName = "B" });
        db.Books.Add(new Book { Id = 1, Title = "Test", Isbn = "111", PublishedYear = 2000, AuthorId = 1 });
        await db.SaveChangesAsync();

        var service = new BorrowingService(db);
        var model = new CreateBorrowingViewModel
        {
            BookId = 1,
            BorrowerName = "Maria Nowak"
        };

        await service.CreateBorrowingAsync(model);

        Assert.Equal(1, await db.Borrowings.CountAsync());
    }
}
