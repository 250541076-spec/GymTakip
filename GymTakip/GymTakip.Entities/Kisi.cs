namespace GymTakip.Entities;

public abstract class Kisi
{ 
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Email { get; set; } = "";
    public string AdSoyad => $"{Ad} {Soyad}";
}