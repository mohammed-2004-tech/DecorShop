using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace DecorShop.Controllers
{
    public class NumbersSuctionController : Controller
    {
        private readonly ApplicationDbContext _db;
        public NumbersSuctionController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            NumbersSuction numbers = _db.NumbersSuction.OrderByDescending(p => p.Id).First();
            return View(numbers);
        }

        public IActionResult AddNumbers()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddNumbers(NumbersSuction number)
        {
            _db.NumbersSuction.Add(number);
            _db.SaveChanges();
            return View();
        }
        
        public IActionResult EditNumbers()
        {
            NumbersSuction numbers = _db.NumbersSuction.OrderByDescending(p => p.Id).First();
            return View(numbers);
        }

        [HttpPost]
        public IActionResult EditNumbers(NumbersSuction number)
        {
            _db.NumbersSuction.Update(number);
            _db.SaveChanges();
            return View();
        }
    }
}
