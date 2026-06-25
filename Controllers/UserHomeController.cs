using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace DecorShop.Controllers
{
    public class UserHomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public UserHomeController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            AboutUs aboutUs = _db.AboutUs.OrderByDescending(p => p.Id).First();
            ViewBag.AboutUs = aboutUs;
            IEnumerable<Category> category = _db.Category;
            ViewBag.Category = category;
            IEnumerable<PhotoAlbum> photos = _db.PhotoAlbum;
            ViewBag.PhotoAlbum = photos;

            ViewBag.ContactUsDes = _db.ContactUsDes.OrderByDescending(p => p.Id).First();

            IEnumerable<OurClients> ourClients = _db.OurClients;
            ViewBag.OurClients = ourClients;

            NumbersSuction numbers = _db.NumbersSuction.OrderByDescending(p => p.Id).First();
            ViewBag.Numbers = numbers;
            return View();
        }
    }
}
