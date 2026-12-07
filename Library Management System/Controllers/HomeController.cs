using Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Library_Management_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(LibraryDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.TotalBooks = _context.Books.Count(b => b.IsActive);
            ViewBag.AvailableBooks = _context.Books
                                        .Where(b => b.IsActive)
                                        .Sum(b => (int?)b.AvailableQuantity) ?? 0;

            ViewBag.TotalMembers = _context.Members.Count();

            ViewBag.CurrentlyBorrowed = _context.Borrowings
                                        .Count(b => b.Status == "Borrowed" || b.Status == "Overdue");

            ViewBag.Overdue = _context.Borrowings
                                .Count(b => b.Status == "Overdue");

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
