using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        // Primary Key
        public int Id { get; set; }

        // Заглавието е задължително
        [Required]

        // Максимална дължина 200 символа
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        // Описание на книгата
        // Не е задължително
        [MaxLength(2000)]
        public string? Description { get; set; }

        // ISBN номер на книгата
        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; } = null!;

        // Година на публикуване
        public int PublishYear { get; set; }

        // Колко копия има налични
        public int CopiesAvailable { get; set; }

        // =========================
        // FOREIGN KEY към Author
        // =========================

        // Това е foreign key колоната в database-а
        public int AuthorId { get; set; }

        // Navigation property към Author
        // "?" означава nullable
        public Author? Author { get; set; }

        // =========================
        // FOREIGN KEY към Category
        // =========================

        public int CategoryId { get; set; }

        // Navigation property към Category
        public Category? Category { get; set; }

        // Един Book може да има много Borrowings
        // Например:
        // различни users могат да заемат книгата във времето
        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}