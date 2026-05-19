using Microsoft.EntityFrameworkCore;
using MedFast.Models;

namespace MedFast.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> users { get; set; }

        public DbSet<Apotek> apotek { get; set; }

        public DbSet<Obat> obat { get; set; }

        public DbSet<StokObat> stok_obat { get; set; }

        public DbSet<Pesanan> pesanan { get; set; }

        public DbSet<DetailPesanan> detail_pesanan { get; set; }

        public DbSet<Pembayaran> pembayaran { get; set; }
    }
}