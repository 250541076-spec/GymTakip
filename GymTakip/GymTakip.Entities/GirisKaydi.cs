namespace GymTakip.Entities;

public class GirisKaydi
{
    public int Id { get; set; }
    public int UyeId { get; set; }
    public Uye? Uye { get; set; }
    public DateTime GirisZamani { get; set; } = DateTime.Now;
}