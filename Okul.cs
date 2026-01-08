using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace KullaniciKayit
{
    public class OkulContext : DbContext
    {
        public DbSet<Ogrenci> Ogrenciler { get; set; } = null!;
        public DbSet<Sinif> Siniflar { get; set; } = null!;
        public DbSet<Kullanici> Kullanicilar { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=OkulDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ogrenci>()
                .HasOne(o => o.Sinif)
                .WithMany(s => s.Ogrenciler)
                .HasForeignKey(o => o.SinifId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }

    public class Ogrenci
    {
        public int OgrenciId { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string Numara { get; set; } = "";
        public int SinifId { get; set; }
        public virtual Sinif? Sinif { get; set; }
    }

    public class Sinif
    {
        public int SinifId { get; set; }
        public string SinifAdi { get; set; } = "";
        public virtual ICollection<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
    }

    public class Kullanici
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; } = "";
        public string Sifre { get; set; } = "";
    }
}