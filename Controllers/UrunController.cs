using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // ViewBag için SelectList kullanımı
using Microsoft.EntityFrameworkCore;
using RestorantMenu.Data;
using RestorantMenu.Models;

namespace RestorantMenu.Controllers
{
    public class UrunController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor: Veritabanı bağlantısı için context'i alıyoruz
        public UrunController(AppDbContext context)
        {
            _context = context;
        }

        // Ürünleri listelemek için Index action'ı
        public async Task<IActionResult> Index()
        {
            // Ürünleri, ait oldukları AltKategori ve Kategori ile birlikte getiriyoruz
            var urunler = await _context.Urunler
                .Include(u => u.AltKategori)
                .ThenInclude(a => a.Kategori)
                .ToListAsync();

            return View(urunler); // View tarafına ürün listesi gönderilir
        }

        // Yeni ürün eklemek için Create (GET) action'ı
        public IActionResult Create()
        {
            // ViewBag ile alt kategori listesini dropdown için gönderiyoruz
            ViewBag.AltKategoriler = new SelectList(_context.AltKategoriler, "Id", "Ad");
            return View(); // Boş form açılır
        }

        // Yeni ürün eklemek için Create (POST) action'ı
        [HttpPost]
        public async Task<IActionResult> Create(Urun urun)
        {
            if (urun.ResimDosyasi != null)
            {
                // wwwroot/uploads klasörünü hazırla
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                // Benzersiz dosya adı oluştur
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(urun.ResimDosyasi.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Dosyayı diske kaydet
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await urun.ResimDosyasi.CopyToAsync(stream);
                }

                // Veritabanına görsel yolunu kaydet
                urun.ResimYolu = "/uploads/" + fileName;
            }

            
                _context.Add(urun);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
           

            ViewBag.AltKategoriler = new SelectList(_context.AltKategoriler, "Id", "Ad", urun.AltKategoriId);
            return View(urun);
        }

        // Ürün düzenlemek için Edit (GET) action'ı
        public async Task<IActionResult> Edit(int id)
        {
            var urun = await _context.Urunler.FindAsync(id); // Ürünü id ile bul
            if (urun == null) return NotFound(); // Bulunamazsa 404 dön

            // ViewBag ile dropdown doldur
            ViewBag.AltKategoriler = new SelectList(_context.AltKategoriler, "Id", "Ad", urun.AltKategoriId);
            return View(urun); // Formu doldurulmuş şekilde aç
        }

        // Ürün düzenlemek için Edit (POST) action'ı
        [HttpPost]
        public async Task<IActionResult> Edit(Urun urun)
        {
            if (ModelState.IsValid)
            {
                _context.Update(urun); // Ürünü güncelle
                await _context.SaveChangesAsync(); // Değişiklikleri kaydet
                return RedirectToAction(nameof(Index)); // Listeye dön
            }

            // Geçersizse tekrar formu aç
            ViewBag.AltKategoriler = new SelectList(_context.AltKategoriler, "Id", "Ad", urun.AltKategoriId);
            return View(urun);
        }

        // Ürün silmek için Delete (GET) – onay ekranı
        public async Task<IActionResult> Delete(int id)
        {
            var urun = await _context.Urunler
                .Include(u => u.AltKategori)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (urun == null) return NotFound();

            return View(urun); // Silmeden önce onay ekranı
        }

        // Ürün silmek için DeleteConfirmed (POST)
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var urun = await _context.Urunler.FindAsync(id);
            if (urun != null)
            {
                _context.Urunler.Remove(urun); // Ürünü sil
                await _context.SaveChangesAsync(); // Değişiklikleri kaydet
            }

            return RedirectToAction(nameof(Index)); // Listeye dön
        }

        // Ürün detayını göstermek için
        public async Task<IActionResult> Details(int id)
        {
            var urun = await _context.Urunler
                .Include(u => u.AltKategori)
                .ThenInclude(a => a.Kategori)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (urun == null) return NotFound();

            return View(urun); // Detay sayfası
        }
    }
}