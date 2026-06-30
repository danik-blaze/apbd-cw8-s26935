using Microsoft.EntityFrameworkCore;
using BibliotekaMVC.Models;

namespace BibliotekaMVC.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.LastName).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(300);
            entity.Property(b => b.Isbn).IsRequired().HasMaxLength(20);

            entity.HasOne(b => b.Author)
                  .WithMany(a => a.Books)
                  .HasForeignKey(b => b.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.HasKey(br => br.Id);
            entity.Property(br => br.BorrowerName).IsRequired().HasMaxLength(200);

            entity.HasOne(br => br.Book)
                  .WithMany(b => b.Borrowings)
                  .HasForeignKey(br => br.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, FirstName = "Adam", LastName = "Mickiewicz" },
            new Author { Id = 2, FirstName = "Bolesław", LastName = "Prus" },
            new Author { Id = 3, FirstName = "Henryk", LastName = "Sienkiewicz" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Pan Tadeusz", Isbn = "978-83-06-00000-1", PublishedYear = 1834, AuthorId = 1 },
            new Book { Id = 2, Title = "Dziady", Isbn = "978-83-06-00000-2", PublishedYear = 1823, AuthorId = 1 },
            new Book { Id = 3, Title = "Lalka", Isbn = "978-83-06-00000-3", PublishedYear = 1890, AuthorId = 2 },
            new Book { Id = 4, Title = "Faraon", Isbn = "978-83-06-00000-4", PublishedYear = 1897, AuthorId = 2 },
            new Book { Id = 5, Title = "Quo Vadis", Isbn = "978-83-06-00000-5", PublishedYear = 1896, AuthorId = 3 }
        );
    }
}
