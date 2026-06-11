using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralama.Data;

namespace AracKiralama.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        ViewBag.MevcutAraclar = _db.Araclar.Count(a => a.Durum == "Mevcut");
        ViewBag.KiradaAraclar = _db.Araclar.Count(a => a.Durum == "Kirada");
        ViewBag.AktifKiralamalar = _db.Kiralamalar.Count();
        ViewBag.ToplamArac = _db.Araclar.Count();

        var aktifKiralamalar = _db.Kiralamalar
            .Include(k => k.Arac)
            .Include(k => k.Kullanici)
            .Where(k => k.IadeTarihi >= DateTime.Now)
            .ToList();

        return View(aktifKiralamalar);
    }
}
