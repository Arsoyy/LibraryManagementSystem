using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    // ApplicationDbContext е главният клас,
    // чрез който Entity Framework комуникира с database-а
    //
    // IdentityDbContext ни дава готови таблици за:
    // Users
    // Roles
    // Login/Register
    // Authentication
    public class ApplicationDbContext : IdentityDbContext
    {
        // Constructor
        // Получава database configuration от Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =========================
        // DATABASE TABLES
        // =========================
        //
        // DbSet<T> казва на EF Core:
        // "Искам този model да стане таблица в SQL Server"

        // Таблица Authors
        public DbSet<Author> Authors { get; set; }

        // Таблица Categories
        public DbSet<Category> Categories { get; set; }

        // Таблица Books
        public DbSet<Book> Books { get; set; }

        // Таблица Borrowings
        public DbSet<Borrowing> Borrowings { get; set; }

        // =========================
        // FLUENT API CONFIGURATION
        // =========================
        //
        // Тук можем да конфигурираме relationships,
        // constraints и database behavior
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // МНОГО ВАЖНО:
            // Това запазва Identity configuration-а
            base.OnModelCreating(builder);

            // =========================
            // BOOK -> AUTHOR
            // =========================
            //
            // Един Book има един Author
            // Един Author има много Books
            builder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId);

            // =========================
            // BOOK -> CATEGORY
            // =========================
            //
            // Един Book има една Category
            // Един Category има много Books
            builder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId);

            // =========================
            // BORROWING -> BOOK
            // =========================
            //
            // Един Borrowing принадлежи на един Book
            // Един Book може да има много Borrowings
            builder.Entity<Borrowing>()
                .HasOne(b => b.Book)
                .WithMany(b => b.Borrowings)
                .HasForeignKey(b => b.BookId);
        }
    }
}