using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DecorShop.Controllers
{
    public class SubscriberController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SubscriberController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<Subscriber> subscribers = _db.Subscriber;
            return View(subscribers);
        }

        [HttpPost]
        public IActionResult AddEmail(Subscriber subscriber)
        {
            _db.Subscriber.Add(subscriber);
            _db.SaveChanges();
            return RedirectToAction("Index", "UserHome");
        }

        public IActionResult DeleteEamil(int? id)
        {
            Subscriber obj = _db.Subscriber.Find(id);
            _db.Subscriber.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
