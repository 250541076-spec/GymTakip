namespace GymTakip.Entities;

public class Uye : Kisi
{
    public DateTime DogumTarihi { get; set; }
    public string Cinsiyet { get; set; } = "";
    public double Boy { get; set; }
    public double Kilo { get; set; }
    public string Hedef { get; set; } = "";
    public DateTime KayitTarihi { get; set; } = DateTime.Today;

    public int? AntrenorId { get; set; }
    public Antrenor? Antrenor { get; set; }


    public int Yas
    {
        get
        {
            int yas = DateTime.Today.Year - DogumTarihi.Year;
            if (DogumTarihi.Date > DateTime.Today.AddYears(-yas))
                yas--;
            return yas;
        }
    }
}