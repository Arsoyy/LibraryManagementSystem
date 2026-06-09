using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Author
    {
        // Primary Key
        // EF Core автоматично разпознава "Id" като primary key
        public int Id { get; set; }

        // Името е задължително
        [Required]

        // Максимална дължина 100 символа
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        // Кратка биография на автора
        // "?" означава, че полето НЕ е задължително
        [MaxLength(1000)]
        public string? Biography { get; set; }

        // Navigation Property
        // Един Author може да има МНОГО книги
        // One-to-Many relationship:
        // Author -> Books
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}