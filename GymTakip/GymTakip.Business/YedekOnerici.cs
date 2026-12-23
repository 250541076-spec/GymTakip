using GymTakip.Entities;

namespace GymTakip.Business
{
    public class YedekOnerici : IAntrenmanOnerici
    {
        public Task<string> OnerAsync(Uye uye)
        {
            string program = "Haftada 3 gün: tüm vücut + 20 dk yürüyüş";

            if (uye.Hedef == "Kilo vermek")
                program = "Haftada 4 gün: 30 dk kardiyo + hafif ağırlık";
            else if (uye.Hedef == "Kas kazanmak")
                program = "Haftada 4 gün: göğüs, sırt, bacak, omuz";

            return Task.FromResult(uye.AdSoyad + " için öneri: " + program);
        }
    }
}