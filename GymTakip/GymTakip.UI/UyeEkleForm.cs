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
    public partial class UyeEkleForm : DevExpress.XtraEditors.XtraForm
    {
        public UyeEkleForm()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            var uye = new Uye
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Telefon = txtTelefon.Text,
                DogumTarihi = dtDogumTarihi.DateTime,
                Email = txtEmail.Text,
                Boy = (double)spnBoy.Value,
                Kilo = (double)spnKilo.Value,
                Cinsiyet = cmbCinsiyet.Text,
                Hedef = cmbHedef.Text,
            };

            try
            {
                new UyeService().Ekle(uye);
                XtraMessageBox.Show("Üye eklendi.");
                Close();
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata");
            }
        }
    }
}