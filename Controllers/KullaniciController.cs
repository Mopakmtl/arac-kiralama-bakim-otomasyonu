using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralama.Data;
using AracKiralama.Models;

namespace AracKiralama.Controllers;

public class KullaniciController : Controller
{
    private readonly AppDbContext _db;

    public KullaniciController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(Kullanici k)
    {
        if (_db.Kullanicilar.Any(x => x.Email == k.Email))
        {
            ModelState.AddModelError("Email", "Bu email zaten kayıtlı.");
            return View(k);
        }
        _db.Kullanicilar.Add(k);
        _db.SaveChanges();
        return RedirectToAction("Login");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string sifre)
    {
        var k = _db.Kullanicilar.FirstOrDefault(x => x.Email == email && x.Sifre == sifre);
        if (k == null)
        {
            ModelState.AddModelError("", "Geçersiz email veya şifre.");
            return View();
        }
        HttpContext.Session.SetInt32("KullaniciId", k.Id);
        HttpContext.Session.SetString("KullaniciAd", k.AdSoyad);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
