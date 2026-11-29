using Kurumsal.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Net;
using System.Net.Mail;
using Kurumsal.Models;

namespace Kurumsal.Controllers
{
    public class HesapController : Controller
    {
        KurumsalContext db;
        public HesapController(KurumsalContext context) {
            db = context;
        }
        public string SHA256Olustur(string sifre)
        {
            byte[] veri = Encoding.UTF8.GetBytes(sifre);
            byte[] hash=SHA256.HashData(veri);
            return Convert.ToHexString(hash);
        }
        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Kayit(string mail,string sifre)
        {
            if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrWhiteSpace(sifre) || sifre.Length<8)
            {
                ViewBag.Mesaj = "Mail ve en az 8 karakter şifre giriniz";
            }
            mail = mail.Trim().ToLowerInvariant();
            var kontrol = db.Kullanicilars.FirstOrDefault(x => x.mail == mail);
            if (kontrol == null) 
            {
                Kullanicilar k = new Kullanicilar();
                k.mail = mail;
                k.sifre = SHA256Olustur(sifre);
                k.durum = false;
                k.kod = 0;
                db.Kullanicilars.Add(k);
                db.SaveChanges();
               
            }
            else
            {
                ViewBag.Mesaj = "Bu mail adresi zaten kayıtlıdır";
                
            }
            return View();
        }
        private void MailGonder(string mail,int kod)
        {
            string gmail = "m.aydin7895@gmail.com";
            string sifre = "xdyz pipz jubu nkua";
            var ayar = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            MailMessage mesaj = new MailMessage();
            mesaj.From = new MailAddress(gmail);
            mesaj.To.Add(mail);
            mesaj.Subject = "Doğrulama kodu";
            mesaj.Body = "Giriş kodunuz : " + kod;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential(gmail,sifre);
            smtp.Send(mesaj);
            
        }
        [HttpPost]
        public IActionResult Giris(string mail,string sifre)
        {
            var pass = SHA256Olustur(sifre);
            var k = db.Kullanicilars.FirstOrDefault(x =>x.mail==mail && x.sifre==pass);
            if (k != null) 
            {
                int kod = RandomNumberGenerator.GetInt32(100000, 999999);
                k.kod = kod;
                db.SaveChanges();
                MailGonder(mail, kod);
                HttpContext.Session.SetInt32("GeciciId", k.id);
                HttpContext.Session.SetInt32("kod", k.kod);
                HttpContext.Session.SetString("mail", k.mail);
                ViewBag.Sonuc = "basarili";
                return RedirectToAction("Profil");
            }
            else
            {
                ViewBag.Mesaj = "mail veya şifreniz hatalıdır";
                return RedirectToAction("Kayit");
            }
           
           
        }
       
    }
}
