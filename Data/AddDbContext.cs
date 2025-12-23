using Microsoft.EntityFrameworkCore;
using RestorantMenu.Models; 

namespace RestorantMenu.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<AltKategori> AltKategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
    }
}
