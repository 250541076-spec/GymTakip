namespace GymTakip.Entities;

public class Paket
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public int SureAy { get; set; }
    public int HaftalikGun { get; set; }

    public decimal Fiyat { get; set; }
}