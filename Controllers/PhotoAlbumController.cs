using DecorShop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System;
using DecorShop.Data;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DecorShop.Controllers
{
    public class PhotoAlbumController : Controller
    {
        private readonly ApplicationDbContext _db;
        public PhotoAlbumController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<PhotoAlbum> allPhotos = _db.PhotoAlbum.Include(u => u.Category);
            //ViewBag.SubTitle = _db.PhotoAlbum.OrderByDescending(p => p.Id).First().SubTitle;
            return View(allPhotos);
        }

        


        public IActionResult AddPhoto()
        {
            ViewBag.CategoryDropDown = _db.Category.Select(i => new SelectListItem
            {
                Text = i.CategoryName,
                Value = i.Id.ToString()
            }).ToList();

            return View();
        }

        [HttpPost]
        public IActionResult AddPhoto(PhotoAlbum photo, List<IFormFile> files)
        {
            foreach (var file in files)
            {
                var filePath = Path.GetTempFileName();
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                string docExtension = Path.GetExtension(file.FileName);
                var guid = Guid.NewGuid().ToString();
                string fileName = "TestFilename" + guid + docExtension;

                string savedFileName = Path.Combine(path, fileName);
                using (var stream = System.IO.File.Create(savedFileName))
                {
                    file.CopyTo(stream);
                }

                PhotoAlbum newPhoto = new PhotoAlbum
                {
                    CategoryId = photo.CategoryId,
                    Image = fileName
                };

                _db.PhotoAlbum.Add(newPhoto);
            }
            _db.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult DeleteRecord(int id)
        {
            PhotoAlbum photo = _db.PhotoAlbum.Find(id);
            _db.PhotoAlbum.Remove(photo);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult EditRecord(int id)
        {
            PhotoAlbum photo = _db.PhotoAlbum.Find(id);
            ViewBag.CategoryDropDown = _db.Category.Select(i => new SelectListItem
            {
                Text = i.CategoryName,
                Value = i.Id.ToString()
            }).ToList();
            return View(photo);
        }

        [HttpPost]
        public IActionResult EditRecord(PhotoAlbum photo, IFormFile Image)
        {
            string CurrentImage = _db.PhotoAlbum.FirstOrDefault(x => x.Id == photo.Id).Image;

            if (Image == null)
            {
                photo.Image = CurrentImage;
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
                photo.Image = fileName;
            }

            var trackedEntity = _db.PhotoAlbum.Local.FirstOrDefault(x => x.Id == photo.Id);
            if (trackedEntity != null)
            {
                _db.Entry(trackedEntity).State = EntityState.Detached;
            }


            _db.PhotoAlbum.Update(photo);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}