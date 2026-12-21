using GymTakip.DataAccess;
using GymTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymTakip.Business;

public class UyelikService
{
    public void Ekle(int uyeId, int paketId, DateTime baslangic)
    {
        using var db = new GymContext();

        if (db.Uyeler.Find(uyeId) == null)
            throw new ArgumentException("Üye seçin.");

        var paket = db.Paketler.Find(paketId);
        if (paket == null)
            throw new ArgumentException("Paket seçin.");

        var uyelik = new Uyelik
        {
            UyeId = uyeId,
            PaketId = paketId,
            BaslangicTarihi = baslangic,
            BitisTarihi = baslangic.AddMonths(paket.SureAy),
            Ucret = paket.Fiyat
        };

        db.Uyelikler.Add(uyelik);
        db.SaveChanges();
    }

    public List<Uyelik> Listele()
    {
        using var db = new GymContext();
        return db.Uyelikler
            .Include(u => u.Uye)
            .Include(u => u.Paket)
            .Include(u => u.Odemeler)
            .ToList();
    }
}