using LibraryManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        // Database context
        private readonly ApplicationDbContext _context;

        // Constructor
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // HOME PAGE
        // =========================
        public IActionResult Index()
        {
            // Dashboard statistics

            ViewBag.TotalBooks =
                _context.Books.Count();

            ViewBag.TotalAuthors =
                _context.Authors.Count();

            ViewBag.TotalCategories =
                _context.Categories.Count();

            ViewBag.BorrowedBooks =
                _context.Borrowings.Count(b => !b.IsReturned);

            return View();
        }
    }
}