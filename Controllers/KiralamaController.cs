using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralama.Data;
using AracKiralama.Models;

namespace AracKiralama.Controllers;

public class KiralamaController : Controller
{
    private readonly AppDbContext _db;

    public KiralamaController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var kiralamalar = _db.Kiralamalar
            .Include(k => k.Arac)
            .Include(k => k.Kullanici)
            .OrderByDescending(k => k.AlisTarihi)
            .ToList();
        return View(kiralamalar);
    }

    public IActionResult Kirala()
    {
        ViewBag.Araclar = _db.Araclar.Where(a => a.Durum == "Mevcut").ToList();
        ViewBag.Kullanicilar = _db.Kullanicilar.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Kirala(int aracId, int kullaniciId, DateTime alisTarihi, DateTime iadeTarihi)
    {
        var arac = _db.Araclar.Find(aracId);
        if (arac.Durum != "Mevcut")
        {
            ModelState.AddModelError("", "Bu araç şu anda kiralanamaz.");
            ViewBag.Araclar = _db.Araclar.Where(a => a.Durum == "Mevcut").ToList();
            ViewBag.Kullanicilar = _db.Kullanicilar.ToList();
            return View();
        }

        if (iadeTarihi <= alisTarihi)
        {
            ModelState.AddModelError("", "İade tarihi alış tarihinden sonra olmalıdır.");
            ViewBag.Araclar = _db.Araclar.Where(a => a.Durum == "Mevcut").ToList();
            ViewBag.Kullanicilar = _db.Kullanicilar.ToList();
            return View();
        }

        var gunSayisi = (iadeTarihi - alisTarihi).Days;
        var toplamUcret = gunSayisi * arac.GunlukUcret;

        var kiralama = new Kiralama
        {
            AracId = aracId,
            KullaniciId = kullaniciId,
            AlisTarihi = alisTarihi,
            IadeTarihi = iadeTarihi,
            AlisKilometre = arac.Kilometre,
            ToplamUcret = toplamUcret
        };

        arac.Durum = "Kirada";
        _db.Kiralamalar.Add(kiralama);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult IadeEt(int id)
    {
        var kiralama = _db.Kiralamalar
            .Include(k => k.Arac)
            .FirstOrDefault(k => k.Id == id);
        if (kiralama == null) return NotFound();
        return View(kiralama);
    }

    [HttpPost]
    public IActionResult IadeEt(int id, int iadeKilometre)
    {
        var kiralama = _db.Kiralamalar
            .Include(k => k.Arac)
            .FirstOrDefault(k => k.Id == id);

        var arac = kiralama.Arac;
        var fark = iadeKilometre - kiralama.AlisKilometre;
        arac.Kilometre += fark;
        kiralama.IadeKilometre = iadeKilometre;

        if (arac.Kilometre - arac.SonBakimKm > 10000)
        {
            arac.Durum = "Bakimda";
        }
        else
        {
            arac.Durum = "Mevcut";
        }

        _db.SaveChanges();
        return RedirectToAction("Index");
    }
}
