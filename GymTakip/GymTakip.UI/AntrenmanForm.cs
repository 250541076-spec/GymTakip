using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GymTakip.Entities;
using DevExpress.XtraEditors;
using GymTakip.Business;


namespace GymTakip.UI
{
    public partial class AntrenmanForm : DevExpress.XtraEditors.XtraForm
    {


        private Uye _uye;

        public AntrenmanForm(Uye uye)
        {
            InitializeComponent();
            _uye = uye;
            lblUye.Text = uye.AdSoyad + " - Hedef: " + uye.Hedef;
            memSonuc.Properties.ReadOnly = true;
        }

        private async void btnOner_Click(object sender, EventArgs e)
        {
            btnOner.Enabled = false;
            memSonuc.Text = "Antrenörün programını hazırlıyor...";
            try
            {
                IAntrenmanOnerici onerici = new GeminiOnerici();
                memSonuc.Text = await onerici.OnerAsync(_uye);
            }
            catch (Exception)
            {
                IAntrenmanOnerici yedek = new YedekOnerici();
                memSonuc.Text = await yedek.OnerAsync(_uye) + Environment.NewLine +
                    "(Yapay zekâya şu an ulaşılamadı, bu yedek öneridir.)";
            }
            btnOner.Enabled = true;
            memSonuc.SelectionStart = 0;
            memSonuc.ScrollToCaret();
        }
    }
}
