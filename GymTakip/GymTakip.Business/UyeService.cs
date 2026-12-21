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

    public void Guncelle(Uye uye)
    {
        Dogrula(uye);

        using var db = new GymContext();
        db.Uyeler.Update(uye);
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
            throw new ArgumentException("Geçerli bir doğum tarihi seçin.");
        if (string.IsNullOrWhiteSpace(uye.Cinsiyet))
            throw new ArgumentException("Cinsiyet boş olamaz.");
        if (uye.Boy < 100 || uye.Boy > 250)
            throw new ArgumentException("Boy 100-250 cm arasında olmalı.");
        if (uye.Kilo < 30 || uye.Kilo > 250)
            throw new ArgumentException("Kilo 30-250 kg arasında olmalı.");

    }
}   