using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GymTakip.Business;
using DevExpress.XtraEditors;
namespace GymTakip.UI
{
    public partial class UyelikEkleForm : DevExpress.XtraEditors.XtraForm
    {
        public UyelikEkleForm()
        {
            InitializeComponent();
            lkpUye.Properties.DataSource = new UyeService().Listele();
            lkpUye.Properties.DisplayMember = "AdSoyad";
            lkpUye.Properties.ValueMember = "Id";
            lkpUye.Properties.NullText = "Üye seçin";
            lkpUye.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Üye"));
            lkpPaket.Properties.DataSource = new PaketService().Listele();
            lkpPaket.Properties.DisplayMember = "Ad";
            lkpPaket.Properties.ValueMember = "Id";
            lkpPaket.Properties.NullText = "Paket seçin";
            lkpPaket.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Pakwt"));
            lkpPaket.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Fiyat", "Fiyat"));
            dtBaslangic.DateTime = DateTime.Today;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (lkpUye.EditValue == null)
                    throw new ArgumentException("Üye seçin.");
                if (lkpPaket.EditValue == null)
                    throw new ArgumentException("Paket seçin.");

                new UyelikService().Ekle((int)lkpUye.EditValue, (int)lkpPaket.EditValue, dtBaslangic.DateTime);
                XtraMessageBox.Show("Üyelik kaydedildi.");
                Close();
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata");
            }
        }
    }
}
