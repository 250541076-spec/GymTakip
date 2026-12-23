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
            IAntrenmanOnerici onerici = new YedekOnerici();
            memSonuc.Text = await onerici.OnerAsync(_uye);
        }
    }
}
