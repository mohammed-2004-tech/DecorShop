using DecorShop.Data;
using DecorShop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DecorShop.Controllers
{
    public class OurClientsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public OurClientsController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<OurClients> ourClients = _db.OurClients;
            return View(ourClients);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(OurClients obj, IFormFile Image)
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

            _db.OurClients.Add(obj);
            _db.SaveChanges();

            return RedirectToAction("Index");

            
        }

        public IActionResult DeleteRecord(int id)
        {
            OurClients clinet = _db.OurClients.Find(id);
            _db.OurClients.Remove(clinet);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult EditRecord(int id)
        {
            OurClients clinet = _db.OurClients.Find(id);
            return View(clinet);
        }

        [HttpPost]
        public IActionResult EditRecord(OurClients clinet, IFormFile Image)
        {
            string CurrentImage = _db.OurClients.FirstOrDefault(x => x.Id == clinet.Id).Image;

            if (Image == null)
            {
                clinet.Image = CurrentImage;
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
                clinet.Image = fileName;
            }

            var trackedEntity = _db.OurClients.Local.FirstOrDefault(x => x.Id == clinet.Id);
            if (trackedEntity != null)
            {
                _db.Entry(trackedEntity).State = EntityState.Detached;
            }


            _db.OurClients.Update(clinet);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

