using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DecorShop.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CategoryController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<Category> categories = _db.Category;
            return View(categories);
        }

        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCategory(Category cateory)
        {
            _db.Category.Add(cateory);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult EditCategory(int? id)
        { 
            var obj = _db.Category.Find(id);
            return View(obj);
        }


        [HttpPost]
        public IActionResult EditCategory(Category obj)
        {
            _db.Category.Update(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteCategory(int? id)
        {
            Category obj = _db.Category.Find(id);
            _db.Category.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}