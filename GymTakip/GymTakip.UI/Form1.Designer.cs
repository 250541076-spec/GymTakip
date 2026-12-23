namespace GymTakip.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnYeniUye = new DevExpress.XtraBars.BarButtonItem();
            btnGuncelle = new DevExpress.XtraBars.BarButtonItem();
            btnSil = new DevExpress.XtraBars.BarButtonItem();
            btnUyelikler = new DevExpress.XtraBars.BarButtonItem();
            btnOnizle = new DevExpress.XtraBars.BarButtonItem();
            btnPdf = new DevExpress.XtraBars.BarButtonItem();
            btnExcel = new DevExpress.XtraBars.BarButtonItem();
            btnAntrenman = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            SuspendLayout();
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Location = new Point(0, 158);
            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(917, 285);
            gridControl1.TabIndex = 2;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // ribbonControl1
            // 
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, btnYeniUye, btnGuncelle, btnSil, btnUyelikler, btnOnizle, btnPdf, btnExcel, btnAntrenman });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.MaxItemId = 9;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.Size = new Size(917, 158);
            // 
            // btnYeniUye
            // 
            btnYeniUye.Caption = "Yeni Üye";
            btnYeniUye.Id = 1;
            btnYeniUye.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnYeniUye.ImageOptions.SvgImage");
            btnYeniUye.Name = "btnYeniUye";
            btnYeniUye.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYeniUye.ItemClick += btnYeniUye_ItemClick;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Caption = "Güncelle";
            btnGuncelle.Id = 2;
            btnGuncelle.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGuncelle.ImageOptions.SvgImage");
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGuncelle.ItemClick += btnGuncelle_ItemClick;
            // 
            // btnSil
            // 
            btnSil.Caption = "Sil";
            btnSil.Id = 3;
            btnSil.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnSil.ImageOptions.SvgImage");
            btnSil.Name = "btnSil";
            btnSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSil.ItemClick += btnSil_ItemClick;
            // 
            // btnUyelikler
            // 
            btnUyelikler.Caption = "Üyelikler";
            btnUyelikler.Id = 4;
            btnUyelikler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnUyelikler.ImageOptions.SvgImage");
            btnUyelikler.Name = "btnUyelikler";
            btnUyelikler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnUyelikler.ItemClick += btnUyelikler_ItemClick;
            // 
            // btnOnizle
            // 
            btnOnizle.Caption = "Önizle";
            btnOnizle.Id = 5;
            btnOnizle.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnOnizle.ImageOptions.SvgImage");
            btnOnizle.Name = "btnOnizle";
            btnOnizle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOnizle.ItemClick += btnOnizle_ItemClick;
            // 
            // btnPdf
            // 
            btnPdf.Caption = "PDF";
            btnPdf.Id = 6;
            btnPdf.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnPdf.ImageOptions.SvgImage");
            btnPdf.Name = "btnPdf";
            btnPdf.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPdf.ItemClick += btnPdf_ItemClick;
            // 
            // btnExcel
            // 
            btnExcel.Caption = "Excel";
            btnExcel.Id = 7;
            btnExcel.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnExcel.ImageOptions.SvgImage");
            btnExcel.Name = "btnExcel";
            btnExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnExcel.ItemClick += btnExcel_ItemClick;
            // 
            // btnAntrenman
            // 
            btnAntrenman.Caption = "Antrenman Öner";
            btnAntrenman.Id = 8;
            btnAntrenman.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnAntrenman.ImageOptions.SvgImage");
            btnAntrenman.Name = "btnAntrenman";
            btnAntrenman.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAntrenman.ItemClick += btnAntrenman_ItemClick;
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup2 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Üyeler";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnYeniUye);
            ribbonPageGroup1.ItemLinks.Add(btnGuncelle);
            ribbonPageGroup1.ItemLinks.Add(btnSil);
            ribbonPageGroup1.ItemLinks.Add(btnUyelikler);
            ribbonPageGroup1.ItemLinks.Add(btnAntrenman);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "İşlemler";
            // 
            // ribbonPageGroup2
            // 
            ribbonPageGroup2.ItemLinks.Add(btnOnizle);
            ribbonPageGroup2.ItemLinks.Add(btnPdf);
            ribbonPageGroup2.ItemLinks.Add(btnExcel);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = "Dışa Aktar";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(917, 443);
            Controls.Add(gridControl1);
            Controls.Add(ribbonControl1);
            Name = "Form1";
            Ribbon = ribbonControl1;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GymTakip - Üye Takip Sistemi";
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem btnYeniUye;
        private DevExpress.XtraBars.BarButtonItem btnGuncelle;
        private DevExpress.XtraBars.BarButtonItem btnSil;
        private DevExpress.XtraBars.BarButtonItem btnUyelikler;
        private DevExpress.XtraBars.BarButtonItem btnOnizle;
        private DevExpress.XtraBars.BarButtonItem btnPdf;
        private DevExpress.XtraBars.BarButtonItem btnExcel;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem btnAntrenman;
    }
}
