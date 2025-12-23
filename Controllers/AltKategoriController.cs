using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestorantMenu.Data;
using RestorantMenu.Models;

namespace RestorantMenu.Controllers
{
    public class AltKategoriController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AltKategoriController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: /AltKategori
        public IActionResult Index()
        {
            var altKategoriler = _context.AltKategoriler
                                         .Include(a => a.Kategori)
                                         .ToList();
            return View(altKategoriler);
        }

        // GET: /AltKategori/Create
        public IActionResult Create()
        {
            ViewBag.KategoriList = new SelectList(_context.Kategoriler, "Id", "Ad");
            return View();
        }

        // POST: /AltKategori/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AltKategori altKategori, IFormFile? ResimDosyasi)
        {
            try
            {
                // Model validasyonunu kontrol et
                
                
                    // Resim yükleme işlemi
                    if (ResimDosyasi != null && ResimDosyasi.Length > 0)
                    {
                        // Dosya uzantısını kontrol et
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var fileExtension = Path.GetExtension(ResimDosyasi.FileName).ToLowerInvariant();

                        if (allowedExtensions.Contains(fileExtension))
                        {
                            // Dosya boyutunu kontrol et (5MB max)
                            if (ResimDosyasi.Length <= 5 * 1024 * 1024)
                            {
                                // Uploads klasörünü oluştur
                                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "altkategoriler");
                                if (!Directory.Exists(uploadsFolder))
                                {
                                    Directory.CreateDirectory(uploadsFolder);
                                }

                                // Benzersiz dosya adı oluştur
                                var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                                // Dosyayı kaydet
                                using (var fileStream = new FileStream(filePath, FileMode.Create))
                                {
                                    await ResimDosyasi.CopyToAsync(fileStream);
                                }

                                // Model'e resim yolunu ata
                                altKategori.ResimYolu = "/images/altkategoriler/" + uniqueFileName;
                            }
                            else
                            {
                                ModelState.AddModelError("ResimDosyasi", "Dosya boyutu 5MB'dan büyük olamaz.");
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("ResimDosyasi", "Sadece JPG, JPEG, PNG ve GIF dosyaları kabul edilir.");
                        }
                    

                    // Eğer model hala geçerliyse kaydet
                    
                        _context.AltKategoriler.Add(altKategori);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Alt kategori başarıyla oluşturuldu!";
                        return RedirectToAction(nameof(Index));
                    }
                
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Bir hata oluştu: " + ex.Message);
            }

            // Hata durumunda dropdown'ı yeniden yükle
            ViewBag.KategoriList = new SelectList(_context.Kategoriler, "Id", "Ad", altKategori.KategoriId);
            return View(altKategori);
        }

        // GET: /AltKategori/Edit/5
        public IActionResult Edit(int id)
        {
            var altKategori = _context.AltKategoriler.Find(id);
            if (altKategori == null)
                return NotFound();

            ViewBag.KategoriList = new SelectList(_context.Kategoriler, "Id", "Ad", altKategori.KategoriId);
            return View(altKategori);
        }

        // POST: /AltKategori/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AltKategori altKategori, IFormFile? ResimDosyasi)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Mevcut kaydı al
                    var mevcutAltKategori = await _context.AltKategoriler.FindAsync(altKategori.Id);
                    if (mevcutAltKategori == null)
                    {
                        return NotFound();
                    }

                    // Eski resim yolunu sakla
                    var eskiResimYolu = mevcutAltKategori.ResimYolu;

                    // Yeni resim yüklendiyse işle
                    if (ResimDosyasi != null && ResimDosyasi.Length > 0)
                    {
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var fileExtension = Path.GetExtension(ResimDosyasi.FileName).ToLowerInvariant();

                        if (allowedExtensions.Contains(fileExtension))
                        {
                            if (ResimDosyasi.Length <= 5 * 1024 * 1024)
                            {
                                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "altkategoriler");
                                if (!Directory.Exists(uploadsFolder))
                                {
                                    Directory.CreateDirectory(uploadsFolder);
                                }

                                var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                                using (var fileStream = new FileStream(filePath, FileMode.Create))
                                {
                                    await ResimDosyasi.CopyToAsync(fileStream);
                                }

                                // Eski resmi sil
                                if (!string.IsNullOrEmpty(eskiResimYolu))
                                {
                                    var eskiDosyaYolu = Path.Combine(_webHostEnvironment.WebRootPath, eskiResimYolu.TrimStart('/'));
                                    if (System.IO.File.Exists(eskiDosyaYolu))
                                    {
                                        System.IO.File.Delete(eskiDosyaYolu);
                                    }
                                }

                                altKategori.ResimYolu = "/images/altkategoriler/" + uniqueFileName;
                            }
                            else
                            {
                                ModelState.AddModelError("ResimDosyasi", "Dosya boyutu 5MB'dan büyük olamaz.");
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("ResimDosyasi", "Sadece JPG, JPEG, PNG ve GIF dosyaları kabul edilir.");
                        }
                    }
                    else
                    {
                        // Yeni resim yüklenmediyse eski resim yolunu koru
                        altKategori.ResimYolu = eskiResimYolu;
                    }

                    if (ModelState.IsValid)
                    {
                        // Değerleri güncelle
                        mevcutAltKategori.Ad = altKategori.Ad;
                        mevcutAltKategori.KategoriId = altKategori.KategoriId;
                        mevcutAltKategori.ResimYolu = altKategori.ResimYolu;

                        _context.AltKategoriler.Update(mevcutAltKategori);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Alt kategori başarıyla güncellendi!";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Bir hata oluştu: " + ex.Message);
            }

            ViewBag.KategoriList = new SelectList(_context.Kategoriler, "Id", "Ad", altKategori.KategoriId);
            return View(altKategori);
        }

        // GET: /AltKategori/Delete/5
        public IActionResult Delete(int id)
        {
            var altKategori = _context.AltKategoriler.Include(a => a.Kategori).FirstOrDefault(a => a.Id == id);
            if (altKategori == null)
                return NotFound();
            return View(altKategori);
        }

        // POST: /AltKategori/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var altKategori = await _context.AltKategoriler.FindAsync(id);
                if (altKategori != null)
                {
                    // Resim dosyasını sil
                    if (!string.IsNullOrEmpty(altKategori.ResimYolu))
                    {
                        var dosyaYolu = Path.Combine(_webHostEnvironment.WebRootPath, altKategori.ResimYolu.TrimStart('/'));
                        if (System.IO.File.Exists(dosyaYolu))
                        {
                            System.IO.File.Delete(dosyaYolu);
                        }
                    }

                    _context.AltKategoriler.Remove(altKategori);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Alt kategori başarıyla silindi!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}