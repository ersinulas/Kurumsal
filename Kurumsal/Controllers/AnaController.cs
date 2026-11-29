using Microsoft.AspNetCore.Mvc;
using System.Security;

namespace Kurumsal.Controllers
{
    public class AnaController : Controller
    {
       
        public IActionResult Index()
        {
           
            return View();
        }
        public IActionResult Hakkimizda()
        {
            return View();
        }
        public IActionResult Servislerimiz()
        {
            return View();
        }
        public IActionResult Portfolyo()
        {
            return View();
        }
        public IActionResult Blog()
        {
            return View();
        }
        public IActionResult Fiyat()
        {
            return View();
        }
        public IActionResult Iletisim()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.Giris = "basarisiz";
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            ViewBag.Giris = "basarisiz";
            if(email=="admin" && password == "123")
            {
                ViewBag.Giris = "basarili";
              
            }
            return View();
        }
    }
}
