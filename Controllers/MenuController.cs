using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantMenu.Data;

namespace RestorantMenu.Controllers
{
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }

        // Ana Sayfa → Tüm Kategorileri Göster
        public async Task<IActionResult> Index()
        {
            var kategoriler = await _context.Kategoriler.ToListAsync();
            return View(kategoriler);
        }

        // Alt Kategoriler → Seçilen Kategoriye göre alt kategorileri getir
        public async Task<IActionResult> AltKategoriler(int id)
        {
            var altKategoriler = await _context.AltKategoriler
                .Where(x => x.KategoriId == id)
                .ToListAsync();

            ViewBag.Kategori = await _context.Kategoriler.FindAsync(id);
            return View(altKategoriler);
        }

        // Ürünler → AltKategoriye bağlı ürünleri getir
        public async Task<IActionResult> Urunler(int id)
        {
            var urunler = await _context.Urunler
                .Where(x => x.AltKategoriId == id)
                .ToListAsync();

            ViewBag.AltKategori = await _context.AltKategoriler.FindAsync(id);
            return View(urunler);
        }
    }
}
