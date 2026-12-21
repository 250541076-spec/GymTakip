namespace GymTakip.UI
{
    partial class UyeliklerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UyeliklerForm));
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnYeniUyelik = new DevExpress.XtraBars.BarButtonItem();
            btnOdemeAl = new DevExpress.XtraBars.BarButtonItem();
            btnOnizle = new DevExpress.XtraBars.BarButtonItem();
            btnPdf = new DevExpress.XtraBars.BarButtonItem();
            btnExcel = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, btnYeniUyelik, btnOdemeAl, btnOnizle, btnPdf, btnExcel });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.MaxItemId = 6;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.Size = new Size(798, 158);
            // 
            // btnYeniUyelik
            // 
            btnYeniUyelik.Caption = "Yeni Üyelik";
            btnYeniUyelik.Id = 1;
            btnYeniUyelik.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnYeniUyelik.ImageOptions.SvgImage");
            btnYeniUyelik.Name = "btnYeniUyelik";
            btnYeniUyelik.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYeniUyelik.ItemClick += btnYeniUyelik_ItemClick;
            // 
            // btnOdemeAl
            // 
            btnOdemeAl.Caption = "Ödeme al";
            btnOdemeAl.Id = 2;
            btnOdemeAl.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnOdemeAl.ImageOptions.SvgImage");
            btnOdemeAl.Name = "btnOdemeAl";
            btnOdemeAl.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOdemeAl.ItemClick += barButtonItem1_ItemClick;
            // 
            // btnOnizle
            // 
            btnOnizle.Caption = "Önizle";
            btnOnizle.Id = 3;
            btnOnizle.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnOnizle.ImageOptions.SvgImage");
            btnOnizle.Name = "btnOnizle";
            btnOnizle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOnizle.ItemClick += btnOnizle_ItemClick;
            // 
            // btnPdf
            // 
            btnPdf.Caption = "PDF";
            btnPdf.Id = 4;
            btnPdf.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnPdf.ImageOptions.SvgImage");
            btnPdf.Name = "btnPdf";
            btnPdf.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPdf.ItemClick += btnPdf_ItemClick;
            // 
            // btnExcel
            // 
            btnExcel.Caption = "Excel";
            btnExcel.Id = 5;
            btnExcel.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnExcel.ImageOptions.SvgImage");
            btnExcel.Name = "btnExcel";
            btnExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnExcel.ItemClick += btnExcel_ItemClick;
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup2 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Üyelikler";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnYeniUyelik);
            ribbonPageGroup1.ItemLinks.Add(btnOdemeAl);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "İşlemler";
            // 
            // ribbonPageGroup2
            // 
            ribbonPageGroup2.ItemLinks.Add(btnOnizle);
            ribbonPageGroup2.ItemLinks.Add(btnPdf);
            ribbonPageGroup2.ItemLinks.Add(btnExcel);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = "ribbonPageGroup2";
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Location = new Point(0, 158);
            gridControl1.MainView = gridView1;
            gridControl1.MenuManager = ribbonControl1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(798, 260);
            gridControl1.TabIndex = 1;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // UyeliklerForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 418);
            Controls.Add(gridControl1);
            Controls.Add(ribbonControl1);
            Name = "UyeliklerForm";
            Ribbon = ribbonControl1;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Üyelikler";
            Load += UyeliklerForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem btnYeniUyelik;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraBars.BarButtonItem btnOdemeAl;
        private DevExpress.XtraBars.BarButtonItem btnOnizle;
        private DevExpress.XtraBars.BarButtonItem btnPdf;
        private DevExpress.XtraBars.BarButtonItem btnExcel;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
    }
}