using GymTakip.DataAccess;
using GymTakip.Entities;
using GymTakip.Business;
namespace GymTakip.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            using (var db = new GymContext())
            {
                db.Database.EnsureCreated();
                if (!db.Paketler.Any())
                {
                    db.Paketler.Add(new Paket { Ad = "1 Aylık", SureAy = 1, HaftalikGun = 3, Fiyat = 2000 });
                    db.Paketler.Add(new Paket { Ad = "3 Aylık", SureAy = 3, HaftalikGun = 3, Fiyat = 5000 });
                    db.Paketler.Add(new Paket { Ad = "6 Aylık", SureAy = 6, HaftalikGun = 6, Fiyat = 8000 });
                    db.Paketler.Add(new Paket { Ad = "12 Aylık", SureAy = 12, HaftalikGun = 6, Fiyat = 12000 });

                    db.SaveChanges();
                }
            }
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.WXI);
            Application.Run(new Form1());
        }
    }
}