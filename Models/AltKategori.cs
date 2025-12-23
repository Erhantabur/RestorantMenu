using System.ComponentModel.DataAnnotations;

namespace RestorantMenu.Models
{
    public class AltKategori
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public int KategoriId { get; set; }

        public Kategori Kategori { get; set; }

        public ICollection<Urun> Urunler { get; set; }

        public string? ResimYolu { get; set; }

    }
}
