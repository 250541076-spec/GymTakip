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
    public partial class UyeliklerForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public UyeliklerForm()
        {
            InitializeComponent();
            gridControl1.DataSource = new UyelikService().Listele();
            TabloyuDuzenle();
        }

        private void TabloyuDuzenle()
        {
            gridView1.OptionsBehavior.Editable = false;
            gridView1.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            gridView1.OptionsView.EnableAppearanceEvenRow = true;
            gridView1.OptionsDetail.EnableMasterViewMode = false;

            gridView1.Columns["Id"].Visible = false;
            gridView1.Columns["UyeId"].Visible = false;
            gridView1.Columns["PaketId"].Visible = false;
            gridView1.Columns["Uye"].Visible = false;
            gridView1.Columns["Paket"].Visible = false;

            gridView1.Columns["UyeAdSoyad"].Caption = "Üye";
            gridView1.Columns["PaketAd"].Caption = "Paket";
            gridView1.Columns["BaslangicTarihi"].Caption = "Başlangıç";
            gridView1.Columns["BitisTarihi"].Caption = "Bitiş";
            gridView1.Columns["Ucret"].Caption = "Ücret";
            gridView1.Columns["KalanBorc"].Caption = "Kalan Borç";
            gridView1.Columns["AktifMi"].Caption = "Aktif";

            gridView1.Columns["UyeAdSoyad"].VisibleIndex = 0;
            gridView1.Columns["PaketAd"].VisibleIndex = 1;
            // Sütunlar içindeki yazıya göre genişlesin
            Shown += (s, e) => gridView1.BestFitColumns();
            gridView1.DataSourceChanged += (s, e) => gridView1.BestFitColumns();

            // Önizleme ve PDF yatay sayfa olsun
            gridView1.PrintInitialize += (s, e) =>
                ((DevExpress.XtraPrinting.PrintingSystemBase)e.PrintingSystem).PageSettings.Landscape = true;
        }

        private void UyeliklerForm_Load(object sender, EventArgs e)
        {

        }

        private void btnYeniUyelik_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var form = new UyelikEkleForm();
            form.ShowDialog();
            gridControl1.DataSource = new UyelikService().Listele();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var uyelik = gridView1.GetFocusedRow() as Uyelik;
            if (uyelik == null)
            {
                XtraMessageBox.Show("Önce bir üyelik seçin.");
                return;
            }
            if (uyelik.KalanBorc == 0)
            {
                XtraMessageBox.Show("Bu üyeliğin borcu yok.");
                return;
            }

            var form = new OdemeEkleForm(uyelik);
            form.ShowDialog();
            gridControl1.DataSource = new UyelikService().Listele();
        }

        private void btnOnizle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            gridControl1.ShowRibbonPrintPreview();
        }

        private void btnPdf_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.Filter = "PDF Dosyası|*.pdf";
            dlg.FileName = "Uyelikler.pdf";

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
            dlg.FileName = "Uyelikler.xlsx";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                gridControl1.ExportToXlsx(dlg.FileName);
                XtraMessageBox.Show("Excel kaydedildi.");
            }
        }
    }
}
