using AspCore.Context;
using AspCore.Models;
using AspCore.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace AspCore.Controllers
{
    public class AnaSayfaController : Controller
    {
        private readonly WebContext _webContext;

        public AnaSayfaController(WebContext webContext)
        {
            _webContext = webContext;
        }
        public IActionResult Index()
        {
            AdminViewModel vm = new AdminViewModel()
            {
                Sliders = _webContext.Sliders.ToList(),
                Abouts = _webContext.Abouts.ToList(),
                Infos = _webContext.Infos.ToList(),
                Services = _webContext.Services.ToList(),
                Galleries = _webContext.Galleries.ToList(),
                News = _webContext.News.ToList(),
                Orders = _webContext.Orders.ToList(),
                Contacts = _webContext.Contacts.ToList(),
                Maps = _webContext.Maps.ToList()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult OrderSubmit(Order order)
        {
            if (ModelState.IsValid)
            {
                _webContext.Orders.Add(order);
                _webContext.SaveChanges();
                TempData["Success"] = "Siparişiniz başarıyla gönderildi!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Lütfen tüm alanları doldurun!";
            return RedirectToAction("Index");
        }
    }
}