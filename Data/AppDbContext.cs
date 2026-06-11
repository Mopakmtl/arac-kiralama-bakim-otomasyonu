using Microsoft.EntityFrameworkCore;
using AracKiralama.Models;

namespace AracKiralama.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Arac> Araclar { get; set; }
    public DbSet<Kiralama> Kiralamalar { get; set; }
}
