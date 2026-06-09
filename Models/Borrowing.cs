using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Models
{
    public class Borrowing
    {
        // Primary Key
        public int Id { get; set; }

        // =========================
        // FOREIGN KEY към Identity User
        // =========================

        // Identity използва string за User Id
        public string UserId { get; set; } = null!;

        // Navigation Property към потребителя
        public IdentityUser User { get; set; } = null!;

        // =========================
        // FOREIGN KEY към Book
        // =========================

        public int BookId { get; set; }

        // Navigation Property към книгата
        public Book Book { get; set; } = null!;

        // Дата на заемане
        // DateTime.Now автоматично задава текущата дата
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        // Дата на връщане
        // Nullable, защото книгата може още да не е върната
        public DateTime? ReturnDate { get; set; }

        // Проверка дали книгата е върната
        public bool IsReturned { get; set; } = false;
    }
}