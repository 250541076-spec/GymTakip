using GymTakip.DataAccess;
using GymTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymTakip.Business;

public class OdemeService
{
    public void Ekle(int uyelikId, decimal tutar, OdemeTuru tur)
    {
        if (tutar <= 0)
            throw new ArgumentException("Tutar 0'dan büyük olmalı.");

        using var db = new GymContext();
        var uyelik = db.Uyelikler
            .Include(u => u.Odemeler)
            .FirstOrDefault(u => u.Id == uyelikId);

        if (uyelik == null)
            throw new ArgumentException("Üyelik bulunamadı.");
        if (tutar > uyelik.KalanBorc)
            throw new ArgumentException("Tutar kalan borçtan fazla olamaz.");

        db.Odemeler.Add(new Odeme
        {
            UyelikId = uyelikId,
            Tutar = tutar,
            Tur = tur
        });
        db.SaveChanges();
    }
}