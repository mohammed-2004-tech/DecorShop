using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System;
using System.Linq;

namespace DecorShop.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _db;
        public UserController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registration(User obj)
        {
            _db.User.Add(obj);
            _db.SaveChanges();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {

            int IsUserValid = _db.User.Where(x => x.Email == email && x.Password == password).Count();
            if (IsUserValid > 0)
            {
                HttpContext.Session.SetString("UserEmailSession", email);
                HttpContext.Session.SetString("UserPasswordSessio", password);

                var user = _db.User.FirstOrDefault(u => u.Email == email && u.Password == password);
                HttpContext.Session.SetString("Username", user.FullName);
                //HttpContext.Session.SetInt32("userId", user.Id);
                //ViewBag.id = user.Id;
                if(email== "admin@gmail.com" && password == "1234567890")
                {
                    return RedirectToAction("Index", "Home");
                }
                return RedirectToAction("Index", "UserHome");
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


    }
}
