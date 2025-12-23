using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestorantMenu.Data;
using RestorantMenu.Models;

namespace RestorantMenu.Controllers
{
    public class KategoriController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public KategoriController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // KATEGORİ LİSTELE
        public async Task<IActionResult> Index()
        {
            return View(await _context.Kategoriler.ToListAsync());
        }

        // KATEGORİ DETAYLARI
        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var kategori = await _context.Kategoriler
                .Include(k => k.AltKategoriler) // Alt kategorileri de getir
                .FirstOrDefaultAsync(k => k.Id == id);

            if (kategori == null) return NotFound();

            return View(kategori);
        }


        // KATEGORİ OLUŞTUR (GET)
        public IActionResult Create()
        {
            return View();
        }

        // KATEGORİ OLUŞTUR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kategori kategori, IFormFile? ResimDosyasi)
        {
            // Görsel yükleme işlemi
            if (ResimDosyasi != null && ResimDosyasi.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "kategoriler");
                Directory.CreateDirectory(uploadsFolder);

                var extension = Path.GetExtension(ResimDosyasi.FileName);
                var uniqueName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(uploadsFolder, uniqueName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await ResimDosyasi.CopyToAsync(stream);

                kategori.ResimYolu = "/images/kategoriler/" + uniqueName;

                _context.Kategoriler.Add(kategori);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(kategori);
        }

        // KATEGORİ DÜZENLE (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var kategori = await _context.Kategoriler.FindAsync(id);
            if (kategori == null) return NotFound();

            return View(kategori);
        }

        // KATEGORİ DÜZENLE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Kategori kategori, IFormFile? ResimDosyasi)
        {
            if (id != kategori.Id) return NotFound();

           
            
                try
                {
                    // Yeni görsel varsa eskiyi sil
                    if (ResimDosyasi != null && ResimDosyasi.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(kategori.ResimYolu))
                        {
                            var eskiYol = Path.Combine(_webHostEnvironment.WebRootPath, kategori.ResimYolu.TrimStart('/'));
                            if (System.IO.File.Exists(eskiYol))
                                System.IO.File.Delete(eskiYol);
                        }

                        var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "kategoriler");
                        Directory.CreateDirectory(uploadsFolder);

                        var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(ResimDosyasi.FileName);
                        var filePath = Path.Combine(uploadsFolder, uniqueName);

                        using var stream = new FileStream(filePath, FileMode.Create);
                        await ResimDosyasi.CopyToAsync(stream);

                        kategori.ResimYolu = "/images/kategoriler/" + uniqueName;
                    }

                    _context.Update(kategori);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Kategoriler.Any(e => e.Id == kategori.Id))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            

            
        }

        // KATEGORİ SİL (GET)
        // KATEGORİ SİL (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            // id null gelmişse 404 döner
            if (id == null)
            {
                return Content("⛔ HATA: ID boş geldi. URL'de ID eksik olabilir.");
            }

            // ID'ye göre kategoriyi veritabanından çek
            var kategori = await _context.Kategoriler
                .Include(k => k.AltKategoriler)
                .FirstOrDefaultAsync(m => m.Id == id);

            // Eğer kategori bulunamadıysa 404 döner
            if (kategori == null)
            {
                return Content($"⛔ HATA: ID bulundu ama veritabanında kategori yok. ID = {id}");
            }

            // Eğer buraya kadar geldiyse, veri bulundu ve view döner
            return View(kategori);
        }


        // KATEGORİ SİL (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);
            if (kategori != null)
            {
                // Bağlı alt kategoriler varsa silme
                var altlar = await _context.AltKategoriler.Where(x => x.KategoriId == id).ToListAsync();
                if (altlar.Any())
                {
                    TempData["Error"] = "Lütfen önce alt kategorileri silin.";
                    return RedirectToAction(nameof(Index));
                }

                // Görsel sil
                if (!string.IsNullOrEmpty(kategori.ResimYolu))
                {
                    var tamYol = Path.Combine(_webHostEnvironment.WebRootPath, kategori.ResimYolu.TrimStart('/'));
                    if (System.IO.File.Exists(tamYol))
                        System.IO.File.Delete(tamYol);
                }

                _context.Kategoriler.Remove(kategori);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kategori silindi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
