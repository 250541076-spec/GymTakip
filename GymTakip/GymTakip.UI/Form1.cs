using GymTakip.Business;
using GymTakip.Entities;
using DevExpress.XtraEditors;
namespace GymTakip.UI
{
    public partial class Form1 : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public Form1()
        {
            InitializeComponent();
            gridControl1.DataSource = new UyeService().Listele();
        }



        private void btnYeniUye_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var form = new UyeEkleForm();
            form.ShowDialog();
            gridControl1.DataSource = new UyeService().Listele();
        }

        private void btnSil_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var uye = gridView1.GetFocusedRow() as Uye;
            if (uye == null)
            {
                XtraMessageBox.Show("Önce tablodan bir üye seçin.");
                return;
            }

            var cevap = XtraMessageBox.Show(uye.AdSoyad + " silinsin mi?", "Onay", MessageBoxButtons.YesNo);
            if (cevap == DialogResult.Yes)
            {
                new UyeService().Sil(uye.Id);
                gridControl1.DataSource = new UyeService().Listele();
            }
        }
    }
}
