using AspCore.Context;
using AspCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspCore.Controllers
{
    public class AdminController : Controller
    {
        private readonly WebContext _context;
        private readonly IWebHostEnvironment _environment;
        public AdminController(WebContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Slider()
        {
            var slider = _context.Sliders.ToList();
            return View(slider);
        }
        public IActionResult AddSlider()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddSlider(Slider model, IFormFile SliderImage)
        {
            // Başlık kontrolü
            if (string.IsNullOrEmpty(model.SliderTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(model);
            }

            // Resim kontrolü
            if (SliderImage == null || SliderImage.Length == 0)
            {
                ViewBag.Error = "Lütfen bir resim seçiniz.";
                return View(model);
            }

            // İzin verilen formatlar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(SliderImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG, PNG yükleyebilirsiniz.";
                return View(model);
            }

            // Benzersiz dosya adı
            string randomFileName = Guid.NewGuid().ToString() + extension;

            // wwwroot/Uploads/Slider klasörü
            string folder = Path.Combine(_environment.WebRootPath, "Uploads", "Slider");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // Tam dosya yolu
            string fullPath = Path.Combine(folder, randomFileName);

            // Fiziksel olarak kaydetme
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                SliderImage.CopyTo(stream);
            }

            // Veritabanına yazılacak yol
            model.SliderImage = "/Uploads/Slider/" + randomFileName;

            // Veritabanı kaydı
            _context.Sliders.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Slider");
        }
        public IActionResult EditSlider(int id)
        {
            var slider = _context.Sliders.Find(id);
            if (slider == null) return NotFound();
            return View(slider);
        }
        [HttpPost]
        public IActionResult EditSlider(int id, Slider slider, IFormFile? SliderImage)
        {
            var dbSlider = _context.Sliders.Find(id);
            if (dbSlider == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrEmpty(slider.SliderTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(dbSlider);
            }

            // Eğer resim yüklenmemişse → sadece başlığı güncelle
            if (SliderImage == null || SliderImage.Length == 0)
            {
                dbSlider.SliderTitle = slider.SliderTitle;
                _context.SaveChanges();
                return RedirectToAction("Slider");
            }

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(SliderImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG, PNG yükleyebilirsiniz.";
                return View(dbSlider);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbSlider.SliderImage))
            {
                string oldImagePath = Path.Combine(_environment.WebRootPath, dbSlider.SliderImage.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            // Yeni dosya adı ve kaydetme
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_environment.WebRootPath, "Uploads", "Slider");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, randomFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                SliderImage.CopyTo(stream);
            }

            // DB nesnesini güncelle
            dbSlider.SliderTitle = slider.SliderTitle;
            dbSlider.SliderImage = "/Uploads/Slider/" + randomFileName;

            _context.SaveChanges();

            return RedirectToAction("Slider");
        }
        public IActionResult DeleteSlider(int id)
        {
            var slider = _context.Sliders.Where(x => x.SliderId == id).FirstOrDefault();
            _context.Sliders.Remove(slider);
            _context.SaveChanges();
            return RedirectToAction("Slider");
        }
        public IActionResult About()
        {
            var abouts = _context.Abouts.ToList();
            return View(abouts);
        }
        public IActionResult EditAbout(int id)
        {
            var dbAbout = _context.Abouts.Find(id);
            if (dbAbout == null) return NotFound();
            return View(dbAbout);
        }
        [HttpPost]
        public IActionResult EditAbout(int id, About about)
        {
            var dbAbout = _context.Abouts.Find(id);
            if (dbAbout == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrEmpty(about.AboutHead))
            {
                ViewBag.Error = "Ana Başlık alanı boş bırakılamaz.";
                return View(dbAbout);
            }
            // Başlık kontrolü
            if (string.IsNullOrEmpty(about.AboutTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(dbAbout);
            }
            // Açıklama kontrolü
            if (string.IsNullOrEmpty(about.AboutDescription))
            {
                ViewBag.Error = "Açıklama alanı boş bırakılamaz.";
                return View(dbAbout);
            }

            dbAbout.AboutHead = about.AboutHead;
            dbAbout.AboutTitle = about.AboutTitle;
            dbAbout.AboutDescription = about.AboutDescription;

            _context.SaveChanges();
            return RedirectToAction("About");
        }
        public IActionResult Info()
        {
            var infos = _context.Infos.ToList();
            return View(infos);
        }
        public IActionResult EditInfo(int id)
        {
            var infos = _context.Infos.Find(id);
            if (infos == null) return NotFound();
            return View(infos);
        }
        [HttpPost]
        public IActionResult EditInfo(int id, Info info, IFormFile? InfoImage)
        {
            var dbInfo = _context.Infos.Find(id);
            if (dbInfo == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrEmpty(info.InfoHead))
            {
                ViewBag.Error = "Ana Başlık alanı boş bırakılamaz.";
                return View(dbInfo);
            }
            // Başlık kontrolü
            if (string.IsNullOrEmpty(info.InfoTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(dbInfo);
            }
            // Açıklama kontrolü
            if (string.IsNullOrEmpty(info.InfoDescription))
            {
                ViewBag.Error = "Açıklama alanı boş bırakılamaz.";
                return View(dbInfo);
            }

            // Eğer resim yüklenmemişse → sadece başlığı güncelle
            if (InfoImage == null || InfoImage.Length == 0)
            {
                dbInfo.InfoHead = info.InfoHead;
                dbInfo.InfoTitle = info.InfoTitle;
                dbInfo.InfoDescription = info.InfoDescription;
                _context.SaveChanges();
                return RedirectToAction("Info");
            }

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(InfoImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG, PNG yükleyebilirsiniz.";
                return View(dbInfo);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbInfo.InfoImage))
            {
                string oldImagePath = Path.Combine(_environment.WebRootPath, dbInfo.InfoImage.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            // Yeni dosya adı ve kaydetme
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_environment.WebRootPath, "Uploads", "Info");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, randomFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                InfoImage.CopyTo(stream);
            }

            // DB nesnesini güncelle
            dbInfo.InfoHead = info.InfoHead;
            dbInfo.InfoTitle = info.InfoTitle;
            dbInfo.InfoDescription = info.InfoDescription;
            dbInfo.InfoImage = "/Uploads/Info/" + randomFileName;

            _context.SaveChanges();

            return RedirectToAction("Info");
        }
        public IActionResult Services()
        {
            var services = _context.Services.ToList();
            return View(services);
        }
        public IActionResult AddServices()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddServices(Services services)
        {
            // Başlık kontrolü
            if (string.IsNullOrEmpty(services.ServicesTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(services);
            }
            // İkon kontrolü
            if (string.IsNullOrEmpty(services.ServicesIcon))
            {
                ViewBag.Error = "İkon alanı boş bırakılamaz.";
                return View(services);
            }
            // Açıklama kontrolü
            if (string.IsNullOrEmpty(services.ServicesDescription))
            {
                ViewBag.Error = "Açıklama alanı boş bırakılamaz.";
                return View(services);
            }

            _context.Services.Add(services);
            _context.SaveChanges();
            return RedirectToAction("Services");
        }
        public IActionResult EditServices(int id)
        {
            var services = _context.Services.Find(id);
            if (services == null) return NotFound();
            return View(services);
        }
        [HttpPost]
        public IActionResult EditServices(int id, Services services)
        {
            var dbServices = _context.Services.Find(id);
            if (dbServices == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrEmpty(services.ServicesTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(dbServices);
            }
            // İkon kontrolü
            if (string.IsNullOrEmpty(services.ServicesIcon))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(dbServices);
            }
            // Açıklama kontrolü
            if (string.IsNullOrEmpty(services.ServicesDescription))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(dbServices);
            }

            dbServices.ServicesTitle = services.ServicesTitle;
            dbServices.ServicesIcon = services.ServicesIcon;
            dbServices.ServicesDescription = services.ServicesDescription;

            _context.SaveChanges();
            return RedirectToAction("Services");
        }
        public IActionResult DeleteServices(int id)
        {
            var services = _context.Services.Where(x => x.ServicesId == id).FirstOrDefault();
            _context.Services.Remove(services);
            _context.SaveChanges();
            return RedirectToAction("Services");
        }
        public IActionResult Gallery()
        {
            var gallery = _context.Galleries.ToList();
            return View(gallery);
        }
        public IActionResult AddGallery()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddGallery(Gallery gallery, IFormFile GalleryImg)
        {
            // Resim kontrolü
            if (GalleryImg == null || GalleryImg.Length == 0)
            {
                ViewBag.Error = "Lütfen bir resim seçiniz.";
                return View(gallery);
            }

            // İzin verilen formatlar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(GalleryImg.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG, PNG yükleyebilirsiniz.";
                return View(gallery);
            }

            // Benzersiz dosya adı
            string randomFileName = Guid.NewGuid().ToString() + extension;

            // wwwroot/Uploads/Gallery klasörü
            string folder = Path.Combine(_environment.WebRootPath, "Uploads", "Gallery");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // Tam dosya yolu
            string fullPath = Path.Combine(folder, randomFileName);

            // Fiziksel olarak kaydetme
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                GalleryImg.CopyTo(stream);
            }

            // Veritabanına yazılacak yol
            gallery.GalleryImg = "/Uploads/Gallery/" + randomFileName;

            // Veritabanı kaydı
            _context.Galleries.Add(gallery);
            _context.SaveChanges();

            return RedirectToAction("Gallery");
        }
        public IActionResult EditGallery(int id)
        {
            var gallery = _context.Galleries.Find(id);
            if (gallery == null) return NotFound();
            return View(gallery);
        }
        [HttpPost]
        public IActionResult EditGallery(int id, Gallery gallery,IFormFile GalleryImg)
        {
            var dbGallery = _context.Galleries.Find(id);
            if (dbGallery == null)
                return NotFound();

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(GalleryImg.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG, PNG yükleyebilirsiniz.";
                return View(dbGallery);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbGallery.GalleryImg))
            {
                string oldImagePath = Path.Combine(_environment.WebRootPath, dbGallery.GalleryImg.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            // Yeni dosya adı ve kaydetme
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_environment.WebRootPath, "Uploads", "Gallery");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, randomFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                GalleryImg.CopyTo(stream);
            }

            // DB nesnesini güncelle
            dbGallery.GalleryImg = "/Uploads/Gallery/" + randomFileName;

            _context.SaveChanges();

            return RedirectToAction("Gallery");
        }
        public IActionResult DeleteGallery(int id)
        {
            var gallery = _context.Galleries.Where(x => x.GalleryId == id).FirstOrDefault();
            _context.Galleries.Remove(gallery);
            _context.SaveChanges();
            return RedirectToAction("Gallery"); 
        }


        public IActionResult Contact() 
        {
            var contact = _context.Contacts.FirstOrDefault();
            return View(contact);
        }
        public IActionResult EditContact()
        {
            var contact = _context.Contacts.FirstOrDefault();
            if (contact == null) return NotFound();
            return View(contact);
        }
        [HttpPost]
        public IActionResult EditContact(Contact nodel)
        {
            var contact = _context.Contacts.FirstOrDefault();
            if (contact == null) return NotFound();

            contact.ContactAddress = nodel.ContactAddress;
            contact.ContactEmail = nodel.ContactEmail;
            contact.ContactPhone = nodel.ContactPhone;

            _context.SaveChanges();
            return RedirectToAction("Contact");
        }


        public IActionResult Settings()
        {
            var settings = _context.Maps.FirstOrDefault();
            return View(settings);
        }
        public IActionResult EditSettings() 
        {
            var settings = _context.Maps.FirstOrDefault();
            if (settings == null) return NotFound();
            return View(settings);
        }
        [HttpPost]
        public IActionResult EditSettings(Maps maps) 
        {
            var settings = _context.Maps.FirstOrDefault();
            if (settings == null) return NotFound();

            settings.MapsLink = maps.MapsLink;

            _context.SaveChanges();
            return RedirectToAction("Settings");
        }


        public IActionResult News()
        {
            var news = _context.News.ToList();
            return View(news);
        }
        public IActionResult AddNews()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddNews(News news, IFormFile NewsImage)
        {
            // Başlık kontrolü
            if (string.IsNullOrEmpty(news.NewsTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(news);
            }
            // Açıklama kontrolü
            if (string.IsNullOrEmpty(news.NewsDescription))
            {
                ViewBag.Error = "Açıklama alanı boş bırakılamaz.";
                return View(news);
            }

            // Resim kontrolü
            if (NewsImage == null || NewsImage.Length == 0)
            {
                ViewBag.Error = "Lütfen bir resim seçiniz.";
                return View(news);
            }

            // İzin verilen formatlar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(NewsImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG, PNG yükleyebilirsiniz.";
                return View(news);
            }

            // Benzersiz dosya adı
            string randomFileName = Guid.NewGuid().ToString() + extension;

            // wwwroot/Uploads/News klasörü
            string folder = Path.Combine(_environment.WebRootPath, "Uploads", "News");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // Tam dosya yolu
            string fullPath = Path.Combine(folder, randomFileName);

            // Fiziksel olarak kaydetme
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                NewsImage.CopyTo(stream);
            }

            // Veritabanına yazılacak yol
            news.NewsImage = "/Uploads/News/" + randomFileName;

            // Veritabanı kaydı
            _context.News.Add(news);
            _context.SaveChanges();

            return RedirectToAction("News");
        }
        public IActionResult EditNews(int id)
        {
            var news = _context.News.Find(id);
            if (news == null) return NotFound();
            return View(news);
        }
        [HttpPost]
        public IActionResult EditNews(int id, News news, IFormFile? NewsImage)
        {
            var dbNews = _context.News.Find(id);
            if (dbNews == null)
                return NotFound();

            // Başlık kontrolü
            if (string.IsNullOrEmpty(news.NewsTitle))
            {
                ViewBag.Error = "Başlık alanı boş bırakılamaz.";
                return View(dbNews);
            }
            // Açıklama kontrolü
            if (string.IsNullOrEmpty(news.NewsDescription))
            {
                ViewBag.Error = "Açıklama alanı boş bırakılamaz.";
                return View(dbNews);
            }

            // Eğer resim yüklenmemişse → sadece başlığı güncelle
            if (NewsImage == null || NewsImage.Length == 0)
            {
                dbNews.NewsTitle = news.NewsTitle;
                dbNews.NewsDescription = news.NewsDescription;
                _context.SaveChanges();
                return RedirectToAction("News");
            }

            // İzin verilen uzantılar
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(NewsImage.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ViewBag.Error = "Sadece JPG, JPEG, PNG yükleyebilirsiniz.";
                return View(dbNews);
            }

            // Eski resmi sil
            if (!string.IsNullOrEmpty(dbNews.NewsImage))
            {
                string oldImagePath = Path.Combine(_environment.WebRootPath, dbNews.NewsImage.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            // Yeni dosya adı ve kaydetme
            string randomFileName = Guid.NewGuid().ToString() + extension;
            string folder = Path.Combine(_environment.WebRootPath, "Uploads", "News");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, randomFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                NewsImage.CopyTo(stream);
            }

            // DB nesnesini güncelle
            dbNews.NewsTitle = news.NewsTitle;
            dbNews.NewsDescription = news.NewsDescription;
            dbNews.NewsImage = "/Uploads/News/" + randomFileName;

            _context.SaveChanges();

            return RedirectToAction("News");
        }
        public IActionResult DeleteNews(int id)
        {
            var news = _context.News.Where(x => x.NewsId == id).FirstOrDefault();
            _context.News.Remove(news);
            _context.SaveChanges();
            return RedirectToAction("News");
        }
    }
}