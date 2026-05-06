using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApplication9.DAL;
using WebApplication9.Helper.Image;
using WebApplication9.Models;

namespace WebApplication9.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
       

        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public IActionResult Index()
        {
            List<Slider> sliders = _db.Sliders.ToList();
            return View(sliders);
            
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Slider slider)
        {

            if (!slider.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (!(slider.ImageFile.Length < 2 * 1024 * 1024))
            {
                ModelState.AddModelError("ImageFile", "File must be maximum 2MB");
                return View();
            }
            //string path =Path.Combine(_env.WebRootPath, "uploads/sliders");
            //string fileName = slider.ImageFile.FileName;
            //string fullPath = Path.Combine( path, fileName);
            //using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            //{
            //    slider.ImageFile.CopyTo(stream);
            //}

            slider.ImageUrl =slider.ImageFile.SaveImage("uploads/sliders",_env);
            
                _db.Sliders.Add(slider);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
