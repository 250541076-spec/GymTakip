namespace GymTakip.Entities;

public class Odeme
{
    public int Id { get; set; }
    public int UyelikId { get; set; }
    public Uyelik? Uyelik { get; set; }
    public decimal Tutar { get; set; }
    public DateTime OdemeTarihi { get; set; } = DateTime.Today;
    public OdemeTuru Tur { get; set; }
}