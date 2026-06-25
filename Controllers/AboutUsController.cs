using Microsoft.AspNetCore.Mvc;
using System.IO;
using System;
using Microsoft.AspNetCore.Http;
using DecorShop.Models;
using DecorShop.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DecorShop.Controllers
{
    public class AboutUsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AboutUsController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            AboutUs aboutUs = _db.AboutUs.OrderByDescending(p => p.Id).First();
            return View(aboutUs);
        }

        [HttpGet]
        public IActionResult CreateAboutUs()
        {
            return View();
        }


        [HttpPost]
        public IActionResult CreateAboutUs(AboutUs aboutUs, IFormFile Image)
        {
            var filePath = Path.GetTempFileName();
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            string docExtension = Path.GetExtension(Image.FileName);
            var guid = Guid.NewGuid().ToString();
            string fileName = "TestFilename" + guid + docExtension;

            string savedFileName = Path.Combine(path, fileName);
            using (var stream = System.IO.File.Create(savedFileName))
            {
                Image.CopyTo(stream);
            }
            aboutUs.Image = fileName;

            _db.AboutUs.Add(aboutUs);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult EditAboutUs()
        {
            AboutUs aboutUs = _db.AboutUs.OrderByDescending(p => p.Id).First();
            return View(aboutUs);
        }

        [HttpPost]
        public IActionResult EditAboutUs(AboutUs aboutUs, IFormFile Image)
        {
            AboutUs aboutUs_ = _db.AboutUs.OrderByDescending(p => p.Id).First();
            string CurrentImage = _db.AboutUs.FirstOrDefault(x => x.Id == aboutUs_.Id).Image;

            if (Image == null)
            {
                aboutUs.Image = CurrentImage;
            }

            else
            {
                var filePath = Path.GetTempFileName();
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                string docExtention = System.IO.Path.GetExtension(Image.FileName);
                var guid = Guid.NewGuid().ToString();
                string fileName = "TestFilename" + guid + docExtention;

                string SavedFileName = Path.Combine(path, fileName);
                using (var stream = System.IO.File.Create(SavedFileName))
                {
                    Image.CopyTo(stream);
                }
                aboutUs.Image = fileName;
            }

            var trackedEntity = _db.AboutUs.Local.FirstOrDefault(x => x.Id == aboutUs.Id);
            if (trackedEntity != null)
            {
                _db.Entry(trackedEntity).State = EntityState.Detached;
            }

            _db.AboutUs.Update(aboutUs);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
