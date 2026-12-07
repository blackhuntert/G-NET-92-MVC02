using Library_Management_System;
using Library_Management_System.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class BorrowingController : Controller
{
    private readonly LibraryDbContext _context;

    public BorrowingController(LibraryDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var borrowings = _context.Borrowings
            .Include(b => b.Member)
            .Include(b => b.Book)
            .OrderByDescending(b => b.BorrowDate)
            .ToList();

        return View(borrowings);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Members = new SelectList(_context.Members, "Id", "Name");
        ViewBag.Books = new SelectList(_context.Books
            .Where(b => b.IsActive && b.AvailableQuantity > 0), "Id", "Title");

        return View();
    }

    [HttpPost]
    public IActionResult Create(int memberId, int bookId)
    {
        var activeBorrowings = _context.Borrowings
            .Count(b => b.MemberId == memberId && (b.Status == "Borrowed" || b.Status == "Overdue"));

        if (activeBorrowings >= 3)
        {
            ModelState.AddModelError("", "العضو لديه بالفعل 3 كتب مستعارة");
            return Create();
        }

        var book = _context.Books.Find(bookId);
        if (book == null || book.AvailableQuantity <= 0)
        {
            ModelState.AddModelError("", "الكتاب غير متاح حالياً");
            return Create();
        }

        var borrowing = new Borrowing
        {
            MemberId = memberId,
            BookId = bookId,
            BorrowDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            Status = "Borrowed"
        };

        book.AvailableQuantity--;

        _context.Borrowings.Add(borrowing);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Return(int id)
    {
        var borrowing = _context.Borrowings
            .Include(b => b.Book)
            .FirstOrDefault(b => b.Id == id);

        if (borrowing == null || borrowing.Status == "Returned")
            return NotFound();

        borrowing.ReturnDate = DateTime.Now;
        borrowing.Status = "Returned";
        borrowing.Book.AvailableQuantity++;

        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}