using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DecorShop.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ContactUsController(ApplicationDbContext db)
        {
            _db = db;            
        }
        public IActionResult Index()
        {
            IEnumerable<ContactUs> contactUs = _db.ContactUs;
            return View(contactUs);
        }

        [HttpPost]
        public IActionResult CreateContactUs (ContactUs contactUs)
        {
            _db.ContactUs.Add (contactUs);
            _db.SaveChanges();
            ViewBag.SuccessMessage = "Your message has been submitted successfully.";
            return RedirectToAction("Index", "UserHome");
        }

        
        public IActionResult DeleteContactRecord (int id)
        {
            ContactUs cu = _db.ContactUs.Find(id);
            _db.ContactUs.Remove(cu);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
