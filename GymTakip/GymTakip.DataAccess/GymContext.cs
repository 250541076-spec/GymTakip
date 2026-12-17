using GymTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymTakip.DataAccess;

public class GymContext : DbContext
{
    public DbSet<Uye> Uyeler { get; set; }
    public DbSet<Antrenor> Antrenorler { get; set; }
    public DbSet<Paket> Paketler { get; set; }
    public DbSet<Uyelik> Uyelikler { get; set; }
    public DbSet<Odeme> Odemeler { get; set; }
    public DbSet<GirisKaydi> GirisKayitlari { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        string yol = Path.Combine(AppContext.BaseDirectory, "gymtakip.db");
        options.UseSqlite($"Data Source={yol}");
    }
}