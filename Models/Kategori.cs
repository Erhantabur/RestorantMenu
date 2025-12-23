using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RestorantMenu.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        // Yeni özellik — Görsel için dosya adı tutulacak
        public string? ResimYolu { get; set; }

        public ICollection<AltKategori> AltKategoriler { get; set; }
    }
}
