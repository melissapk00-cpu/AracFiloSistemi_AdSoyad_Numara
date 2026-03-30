
using AracFiloSistemi.Data;
using AracFiloSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions; // Sayfalama paketi eklentisi

namespace AracFiloSistemi.Controllers
{
    public class AracController : Controller
    {
        private readonly AppDbContext _context;

        public AracController(AppDbContext context)
        {
            _context = context;
        }

        // LİSTELEME (Sıralama, Arama ve Görünüm Seçenekli)
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, string view, int? page)
        {
            ViewData["CurrentSort"] = sortOrder;
            // Sıralama döngüsü: Varsayılan (ID) -> Artan -> Azalan -> Varsayılan
            ViewData["FiyatSortParm"] = sortOrder == "fiyat_asc" ? "fiyat_desc" : (sortOrder == "fiyat_desc" ? "" : "fiyat_asc");
            ViewData["YilSortParm"] = sortOrder == "yil_asc" ? "yil_desc" : (sortOrder == "yil_desc" ? "" : "yil_asc");

            if (searchString != null) { page = 1; }
            else { searchString = currentFilter; }

            ViewData["CurrentFilter"] = searchString;

            view = string.IsNullOrEmpty(view) ? "list" : view;
            ViewData["ViewType"] = view;

            int pageNumber = page ?? 1;
            int pageSize = (view == "grid") ? 6 : 5;

            var araclar = from a in _context.Araclar select a;

            if (!string.IsNullOrEmpty(searchString))
            {
                araclar = araclar.Where(a => a.Marka.Contains(searchString) || a.Model.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "fiyat_asc": araclar = araclar.OrderBy(a => a.GunlukFiyat); break;
                case "fiyat_desc": araclar = araclar.OrderByDescending(a => a.GunlukFiyat); break;
                case "yil_asc": araclar = araclar.OrderBy(a => a.Yil); break;
                case "yil_desc": araclar = araclar.OrderByDescending(a => a.Yil); break;
                default: araclar = araclar.OrderByDescending(a => a.Id); break;
            }

            return View(araclar.ToPagedList(pageNumber, pageSize));
        }

        // EKLEME EKRANI GETİR
        public IActionResult Create()
        {
            return View();
        }

        // EKLEME İŞLEMİ YAP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Arac arac)
        {
            if (ModelState.IsValid)
            {
                _context.Add(arac);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(arac);
        }

        // DÜZENLEME EKRANI GETİR
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var arac = _context.Araclar.Find(id);
            if (arac == null) return NotFound();

            return View(arac);
        }

        // DÜZENLEME İŞLEMİNİ KAYDET
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Arac arac)
        {
            if (id != arac.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(arac);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(arac);
        }

        // SİLME EKRANI GETİR
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var arac = _context.Araclar.Find(id);
            if (arac == null) return NotFound();

            return View(arac);
        }

        // SİLME İŞLEMİNİ ONAYLA
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var arac = _context.Araclar.Find(id);
            if (arac != null)
            {
                _context.Araclar.Remove(arac);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}