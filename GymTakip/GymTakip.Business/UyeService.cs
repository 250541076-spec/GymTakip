using GymTakip.DataAccess;
using GymTakip.Entities;

namespace GymTakip.Business;

public class UyeService
{
    public void Ekle(Uye uye)
    {
        Dogrula(uye);

        using var db = new GymContext();
        db.Uyeler.Add(uye);
        db.SaveChanges();
    }

    public void Sil(int id)
    {
        using var db = new GymContext();
        var uye = db.Uyeler.Find(id);

        if (uye == null)
            throw new ArgumentException("Üye bulunamadı.");

        db.Uyeler.Remove(uye);
        db.SaveChanges();
    }

    public List<Uye> Listele()
    {
        using var db = new GymContext();
        return db.Uyeler.ToList();
    }

    private void Dogrula(Uye uye)
    {
        if (string.IsNullOrWhiteSpace(uye.Ad))
            throw new ArgumentException("Ad boş olamaz.");
        if (string.IsNullOrWhiteSpace(uye.Soyad))
            throw new ArgumentException("Soyad boş olamaz.");
        if (uye.Telefon.Length != 11)
            throw new ArgumentException("Telefon 11 haneli olmalı.");
        if (uye.Yas < 10)
            throw new ArgumentException("Üye en az 10 yaşında olmalı.");
        if (uye.Yas > 100)
            throw new ArgumentException("Geçerli bir doğum tarihi seçin");
            
    }
}   