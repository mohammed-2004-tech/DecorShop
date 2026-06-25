using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DecorShop.Controllers
{
    public class ContactUsDesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ContactUsDesController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            IEnumerable<ContactUsDes> contactUsDes = _db.ContactUsDes;
            return View(contactUsDes);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ContactUsDes obj)
        {
            _db.ContactUsDes.Add(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
