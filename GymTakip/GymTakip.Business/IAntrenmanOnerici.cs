using GymTakip.Entities;

namespace GymTakip.Business
{
    public interface IAntrenmanOnerici
    {
        Task<string> OnerAsync(Uye uye);
    }
}