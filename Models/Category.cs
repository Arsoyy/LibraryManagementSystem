using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Category
    {
        // Primary Key
        public int Id { get; set; }

        // Името на категорията е задължително
        [Required]

        // Максимум 50 символа
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        // Един Category може да съдържа много Books
        // One-to-Many relationship
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}