using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralama.Data;
using AracKiralama.Models;

namespace AracKiralama.Controllers;

public class AracController : Controller
{
    private readonly AppDbContext _db;

    public AracController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index(string marka, string model, string durum)
    {
        var araclar = _db.Araclar.AsQueryable();

        if (!string.IsNullOrEmpty(marka))
            araclar = araclar.Where(a => a.Marka.Contains(marka));
        if (!string.IsNullOrEmpty(model))
            araclar = araclar.Where(a => a.Model.Contains(model));
        if (!string.IsNullOrEmpty(durum))
            araclar = araclar.Where(a => a.Durum == durum);

        return View(araclar.ToList());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Arac a)
    {
        if (ModelState.IsValid)
        {
            _db.Araclar.Add(a);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(a);
    }

    public IActionResult Edit(int id)
    {
        var a = _db.Araclar.Find(id);
        if (a == null) return NotFound();
        return View(a);
    }

    [HttpPost]
    public IActionResult Edit(Arac a)
    {
        if (ModelState.IsValid)
        {
            _db.Araclar.Update(a);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(a);
    }

    public IActionResult Delete(int id)
    {
        var a = _db.Araclar.Find(id);
        if (a == null) return NotFound();
        return View(a);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var a = _db.Araclar.Find(id);
        _db.Araclar.Remove(a);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var a = _db.Araclar.Find(id);
        if (a == null) return NotFound();
        return View(a);
    }
}
