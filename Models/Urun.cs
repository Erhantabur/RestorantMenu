using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestorantMenu.Models
{
    public class Urun
    {
        public int Id { get; set; } // int olmalı

        [Required(ErrorMessage = "Ürün adı boş bırakılamaz")]
        public string Ad { get; set; }

        public string? Icerik { get; set; } // açıklama isteğe bağlı

        public string? ResimYolu { get; set; } // dosya adı veya yol

        // İlişki: Her ürün bir alt kategoriye aittir
        [Required]
        public int AltKategoriId { get; set; }

        public decimal? Fiyat { get; set; }

        [NotMapped]
        public IFormFile? ResimDosyasi { get; set; }


        public AltKategori AltKategori { get; set; }
    }
}

