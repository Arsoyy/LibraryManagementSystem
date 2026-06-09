using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using System.Linq;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    // Само логнати users могат да borrow-ват
    [Authorize]

    public class BorrowingsController : Controller
    {
        // Database context
        private readonly ApplicationDbContext _context;

        // User manager
        // Използва се за взимане на текущия user
        private readonly UserManager<IdentityUser> _userManager;

        // Constructor
        public BorrowingsController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;

            _userManager = userManager;
        }

        // =========================
        // BORROW BOOK
        // =========================
        public async Task<IActionResult> Borrow(int bookId)
        {
            // Намираме книгата
            var book = await _context.Books.FindAsync(bookId);

            // Ако книгата не съществува
            if (book == null)
            {
                return NotFound();
            }

            // Проверка дали има налични копия
            if (book.CopiesAvailable <= 0)
            {
                TempData["Error"] = "No copies available.";

                return RedirectToAction(
                    "Index",
                    "Books");
            }

            // Взимаме текущия логнат user
            var user = await _userManager.GetUserAsync(User);

            // =========================
            // CHECK FOR ACTIVE BORROWING
            // =========================
            //
            // Проверяваме дали user-ът
            // вече е заел тази книга
            // и още не я е върнал
            bool alreadyBorrowed = await _context.Borrowings.AnyAsync(b =>

                b.BookId == bookId &&

                b.UserId == user.Id &&

                b.IsReturned == false);

            if (alreadyBorrowed)
            {
                TempData["Error"] =
                    "You have already borrowed this book.";

                return RedirectToAction(
                    "Index",
                    "Books");
            }

            // Създаваме Borrowing object
            var borrowing = new Borrowing
            {
                // Id на user-а
                UserId = user.Id,

                // Id на книгата
                BookId = book.Id,

                // Дата на заемане
                BorrowDate = DateTime.Now,

                // Книгата още не е върната
                IsReturned = false
            };

            // Намаляваме наличните копия
            book.CopiesAvailable--;

            // Добавяме Borrowing record
            _context.Borrowings.Add(borrowing);

            // Save към database-а
            await _context.SaveChangesAsync();

            TempData["Success"] = "Book borrowed successfully.";

            // Връща към Books page
            return RedirectToAction(
                "Index",
                "Books");
        }
        // =========================
        // MY BORROWED BOOKS
        // =========================
        public async Task<IActionResult> MyBooks()
        {
            // Взимаме текущия логнат user
            var user = await _userManager.GetUserAsync(User);

            // Зареждаме borrowing records
            // само за текущия user
            var borrowings = await _context.Borrowings

                // Зарежда Book navigation property
                .Include(b => b.Book)

                // Само за текущия user
                .Where(b => b.UserId == user.Id)

                // Най-новите първо
                .OrderByDescending(b => b.BorrowDate)

                .ToListAsync();

            return View(borrowings);
        }
        // =========================
        // RETURN BOOK
        // =========================
        public async Task<IActionResult> Return(int id)
        {
            // Търсим borrowing record-а
            var borrowing = await _context.Borrowings

                // Зареждаме Book navigation property
                .Include(b => b.Book)

                .FirstOrDefaultAsync(b => b.Id == id);

            // Ако няма такъв borrowing
            if (borrowing == null)
            {
                return NotFound();
            }

            // Ако вече е върната
            if (borrowing.IsReturned)
            {
                return RedirectToAction(nameof(MyBooks));
            }

            // Маркираме като върната
            borrowing.IsReturned = true;

            // Задаваме дата на връщане
            borrowing.ReturnDate = DateTime.Now;

            // Увеличаваме наличните копия
            borrowing.Book.CopiesAvailable++;

            // Save към database-а
            await _context.SaveChangesAsync();

            TempData["Success"] = "Book returned successfully.";

            // Връща към MyBooks page
            return RedirectToAction(nameof(MyBooks));
        }
    }
}