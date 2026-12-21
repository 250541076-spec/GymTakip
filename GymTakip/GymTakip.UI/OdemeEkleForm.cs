using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GymTakip.Business;
using GymTakip.Entities;
using DevExpress.XtraEditors;
namespace GymTakip.UI
{
    public partial class OdemeEkleForm : DevExpress.XtraEditors.XtraForm
    {
        private Uyelik _uyelik;
        public OdemeEkleForm(Uyelik uyelik)
        {
            InitializeComponent();
            _uyelik = uyelik;

            lblBilgi.Text = uyelik.UyeAdSoyad + " - Kalan borç: " + uyelik.KalanBorc + " TL";
            spnTutar.Value = uyelik.KalanBorc;

            cmbTur.Properties.Items.AddRange(Enum.GetValues(typeof(OdemeTuru)));
            cmbTur.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                new OdemeService().Ekle(_uyelik.Id, spnTutar.Value, (OdemeTuru)cmbTur.SelectedItem);
                XtraMessageBox.Show("Ödeme alındı.");
                Close();
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata");
            }
        }
    }
}
