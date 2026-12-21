namespace GymTakip.Entities;

public class Uyelik
{
    public int Id { get; set; }

    public int UyeId { get; set; }
    public Uye? Uye { get; set; }
    public int PaketId{ get; set; }
    public Paket? Paket { get; set; }

    public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
    public DateTime BitisTarihi { get; set; }
    public decimal Ucret { get; set; }
    public List<Odeme> Odemeler { get; set; } = new();

    public decimal KalanBorc => Ucret - Odemeler.Sum(o => o.Tutar);

    public bool AktifMi => BaslangicTarihi <= DateTime.Today && BitisTarihi >= DateTime.Today;

    public string UyeAdSoyad => Uye?.AdSoyad ?? "";
    public string PaketAd => Paket?.Ad ?? "";
}





