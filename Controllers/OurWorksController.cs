using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using System;
using System.Linq;

namespace DecorShop.Controllers
{
    public class OurWorksController : Controller
    {
        private readonly ApplicationDbContext _db;
        public OurWorksController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<OurWorks> ourWorks = _db.OurWorks;
            return View(ourWorks);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(OurWorks obj, IFormFile Image)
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
            obj.Image = fileName;

            _db.OurWorks.Add(obj);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult DeleteRecord(int id)
        {
            OurWorks Work = _db.OurWorks.Find(id);
            _db.OurWorks.Remove(Work);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult EditRecord(int id)
        {
            OurWorks Work = _db.OurWorks.Find(id);
            return View(Work);
        }

        [HttpPost]
        public IActionResult EditRecord(OurWorks Work, IFormFile Image)
        {
            string CurrentImage = _db.OurWorks.FirstOrDefault(x => x.Id == Work.Id).Image;

            if (Image == null)
            {
                Work.Image = CurrentImage;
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
                Work.Image = fileName;
            }

            var trackedEntity = _db.OurWorks.Local.FirstOrDefault(x => x.Id == Work.Id);
            if (trackedEntity != null)
            {
                _db.Entry(trackedEntity).State = EntityState.Detached;
            }


            _db.OurWorks.Update(Work);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}