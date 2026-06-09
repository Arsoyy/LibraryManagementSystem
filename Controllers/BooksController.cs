using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: BOOKS
    // =========================
    // BOOKS LIST + SEARCH
    // =========================
    public async Task<IActionResult> Index(string searchString)
    {
        // Започваме query към Books
        var booksQuery = _context.Books

            // Зареждаме Author
            .Include(b => b.Author)

            // Зареждаме Category
            .Include(b => b.Category)

            // IQueryable позволява dynamic filtering
            .AsQueryable();

        // =========================
        // SEARCH
        // =========================
        //
        // Ако user е написал текст
        if (!string.IsNullOrEmpty(searchString))
        {
            // Филтрираме по Title
            booksQuery = booksQuery.Where(b =>

                b.Title.Contains(searchString));
        }

        // Изпращаме search текста към View
        ViewData["CurrentFilter"] = searchString;

        // Изпълняваме query-то
        return View(await booksQuery.ToListAsync());
    }

    // GET: BOOKS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Зареждаме книгата +
        // свързаните Author и Category
        var book = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    // GET: BOOKS/Create
    // GET: BOOKS/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        // =========================
        // Dropdown за Authors
        // =========================
        //
        // SelectList взима:
        // 1. Данните от database-а
        // 2. Value field (Id)
        // 3. Text field (Name)
        //
        // Това ще напълни dropdown менюто
        ViewBag.AuthorId = new SelectList(_context.Authors, "Id", "Name");

        // =========================
        // Dropdown за Categories
        // =========================
        ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");

        return View();
    }

    // POST: BOOKS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    // POST: BOOKS/Create
    //
    // [HttpPost] означава:
    // този метод се извиква при submit на form-а
    [HttpPost]

    //
    // Проверява anti-forgery token
    // защита срещу CSRF атаки
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Title,Description,ISBN,PublishYear,CopiesAvailable,AuthorId,CategoryId")] Book book)
    {
        // Проверява дали всички validation rules са изпълнени
        if (ModelState.IsValid)
        {
            // Добавя книгата в database-а
            _context.Add(book);

            // Записва промените в SQL Server
            await _context.SaveChangesAsync();

            // Връща към Index page
            return RedirectToAction(nameof(Index));
        }

        // Ако има грешка:
        // зареждаме dropdown-ите отново
        ViewBag.AuthorId = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);

        ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);

        return View(book);
    }

    // GET: BOOKS/Edit/5
    // GET: BOOKS/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        // Проверка дали id е null
        if (id == null)
        {
            return NotFound();
        }

        // Търсим книгата в database-а
        var book = await _context.Books.FindAsync(id);

        // Ако няма такава книга
        if (book == null)
        {
            return NotFound();
        }

        // =========================
        // Dropdown за Authors
        // =========================
        //
        // Последният параметър:
        // book.AuthorId
        //
        // задава кой author да е selected
        ViewBag.AuthorId = new SelectList(
            _context.Authors,
            "Id",
            "Name",
            book.AuthorId);

        // =========================
        // Dropdown за Categories
        // =========================
        ViewBag.CategoryId = new SelectList(
            _context.Categories,
            "Id",
            "Name",
            book.CategoryId);

        return View(book);
    }

    // POST: BOOKS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    // POST: BOOKS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,

        [Bind("Id,Title,Description,ISBN,PublishYear,CopiesAvailable,AuthorId,CategoryId")]
    Book book)
    {
        // Проверка дали URL id съвпада с Book id
        if (id != book.Id)
        {
            return NotFound();
        }

        // Validation check
        if (ModelState.IsValid)
        {
            try
            {
                // Update на книгата
                _context.Update(book);

                // Save към SQL Server
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Ако книгата не съществува
                if (!BookExists(book.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // Връща към Books list
            return RedirectToAction(nameof(Index));
        }

        // Ако има validation error:
        // reload-ваме dropdown-ите

        ViewBag.AuthorId = new SelectList(
            _context.Authors,
            "Id",
            "Name",
            book.AuthorId);

        ViewBag.CategoryId = new SelectList(
            _context.Categories,
            "Id",
            "Name",
            book.CategoryId);

        return View(book);
    }

    // GET: BOOKS/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Зареждаме и Author/Category
        // за да ги покажем в delete page
        var book = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    // POST: BOOKS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookExists(int? id)
    {
        return _context.Books.Any(e => e.Id == id);
    }
}
