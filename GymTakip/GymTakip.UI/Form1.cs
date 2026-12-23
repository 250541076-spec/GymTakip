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
            TabloyuDuzenle();
        }

        private void TabloyuDuzenle()
        {
            gridView1.OptionsBehavior.Editable = false;
            gridView1.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            gridView1.OptionsView.EnableAppearanceEvenRow = true;

            gridView1.Columns["Id"].Visible = false;
            gridView1.Columns["DogumTarihi"].Caption = "Doğum Tarihi";
            gridView1.Columns["Antrenor"].Visible = false;
            gridView1.Columns["AntrenorId"].Visible = false;
            gridView1.Columns["AdSoyad"].Visible = false;
            gridView1.Columns["KayitTarihi"].Caption = "Kayıt Tarihi";
            gridView1.Columns["Yas"].Caption = "Yaş";

            gridView1.Columns["Ad"].VisibleIndex = 0;
            gridView1.Columns["Soyad"].VisibleIndex = 1;
            gridView1.Columns["Telefon"].VisibleIndex = 2;
            // Sütunlar içindeki yazıya göre genişlesin
            Shown += (s, e) => gridView1.BestFitColumns();
            gridView1.DataSourceChanged += (s, e) => gridView1.BestFitColumns();

            // Önizleme ve PDF yatay sayfa olsun
            gridView1.PrintInitialize += (s, e) =>
                ((DevExpress.XtraPrinting.PrintingSystemBase)e.PrintingSystem).PageSettings.Landscape = true;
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

        private void btnGuncelle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var uye = gridView1.GetFocusedRow() as Uye;
            if (uye == null)
            {
                XtraMessageBox.Show("Önce tablodan bir üye seçin.");
                return;
            }

            var form = new UyeEkleForm(uye);
            form.ShowDialog();
            gridControl1.DataSource = new UyeService().Listele();
        }

        private void btnUyelikler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            new UyeliklerForm().ShowDialog();
        }

        private void btnOnizle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            gridControl1.ShowRibbonPrintPreview();
        }

        private void btnPdf_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.Filter = "PDF Dosyası|*.pdf";
            dlg.FileName = "Uyeler.pdf";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                gridControl1.ExportToPdf(dlg.FileName);
                XtraMessageBox.Show("PDF kaydedildi.");
            }
        }

        private void btnExcel_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.Filter = "Excel Dosyası|*.xlsx";
            dlg.FileName = "Uyeler.xlsx";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                gridControl1.ExportToXlsx(dlg.FileName);
                XtraMessageBox.Show("Excel kaydedildi.");
            }
        }

        private void btnAntrenman_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var uye = gridView1.GetFocusedRow() as Uye;
            if (uye == null)
            {
                XtraMessageBox.Show("Önce tablodan bir üye seçin.");
                return;
            }

            new AntrenmanForm(uye).ShowDialog();
        }
    }
}
