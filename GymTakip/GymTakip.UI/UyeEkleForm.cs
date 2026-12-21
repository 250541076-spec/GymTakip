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
        private Uye? _duzenlenecek;
        public UyeEkleForm()
        {
            InitializeComponent();
        }
      
        public UyeEkleForm(Uye uye) : this()
        {
            _duzenlenecek = uye;
            Text = "Üye Güncelle";

            txtAd.Text = uye.Ad;
            txtSoyad.Text = uye.Soyad;
            txtTelefon.Text = uye.Telefon;
            txtEmail.Text = uye.Email;
            cmbCinsiyet.Text = uye.Cinsiyet;
            cmbHedef.Text = uye.Hedef;
            dtDogumTarihi.DateTime = uye.DogumTarihi;
            spnBoy.Value = (decimal)uye.Boy;
            spnKilo.Value = (decimal)uye.Kilo;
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
                if (_duzenlenecek == null)
                {
                    new UyeService().Ekle(uye);
                }
                else
                {
                    uye.Id = _duzenlenecek.Id;
                    uye.KayitTarihi = _duzenlenecek.KayitTarihi;
                    new UyeService().Guncelle(uye);
                }
                XtraMessageBox.Show("Kaydedildi.");
                Close();
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata");
            }
        }
    }
}