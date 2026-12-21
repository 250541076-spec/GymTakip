using GymTakip.DataAccess;
using GymTakip.Entities;

namespace GymTakip.Business;

public class PaketService
{
    public List<Paket> Listele()
    {
        using var db = new GymContext();
        return db.Paketler.ToList();
    }
}