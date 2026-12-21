namespace GymTakip.UI
{
    partial class UyelikEkleForm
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
            lblUye = new DevExpress.XtraEditors.LabelControl();
            lkpUye = new DevExpress.XtraEditors.LookUpEdit();
            lblPaket = new DevExpress.XtraEditors.LabelControl();
            lkpPaket = new DevExpress.XtraEditors.LookUpEdit();
            lblBaslangic = new DevExpress.XtraEditors.LabelControl();
            dtBaslangic = new DevExpress.XtraEditors.DateEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)lkpUye.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpPaket.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties.CalendarTimeProperties).BeginInit();
            SuspendLayout();
            // 
            // lblUye
            // 
            lblUye.Location = new Point(20, 23);
            lblUye.Name = "lblUye";
            lblUye.Size = new Size(19, 13);
            lblUye.TabIndex = 0;
            lblUye.Text = "Üye";
            // 
            // lkpUye
            // 
            lkpUye.Location = new Point(130, 20);
            lkpUye.Name = "lkpUye";
            lkpUye.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpUye.Size = new Size(200, 20);
            lkpUye.TabIndex = 1;
            // 
            // lblPaket
            // 
            lblPaket.Location = new Point(20, 63);
            lblPaket.Name = "lblPaket";
            lblPaket.Size = new Size(27, 13);
            lblPaket.TabIndex = 2;
            lblPaket.Text = "Paket";
            // 
            // lkpPaket
            // 
            lkpPaket.Location = new Point(130, 60);
            lkpPaket.Name = "lkpPaket";
            lkpPaket.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpPaket.Size = new Size(200, 20);
            lkpPaket.TabIndex = 3;
            // 
            // lblBaslangic
            // 
            lblBaslangic.Location = new Point(20, 103);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(44, 13);
            lblBaslangic.TabIndex = 4;
            lblBaslangic.Text = "Başlangıç";
            // 
            // dtBaslangic
            // 
            dtBaslangic.EditValue = null;
            dtBaslangic.Location = new Point(130, 100);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Size = new Size(200, 20);
            dtBaslangic.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(130, 150);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // UyelikEkleForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 218);
            Controls.Add(btnKaydet);
            Controls.Add(dtBaslangic);
            Controls.Add(lblBaslangic);
            Controls.Add(lkpPaket);
            Controls.Add(lblPaket);
            Controls.Add(lkpUye);
            Controls.Add(lblUye);
            Name = "UyelikEkleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni Üyelik";
            ((System.ComponentModel.ISupportInitialize)lkpUye.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpPaket.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblUye;
        private DevExpress.XtraEditors.LookUpEdit lkpUye;
        private DevExpress.XtraEditors.LabelControl lblPaket;
        private DevExpress.XtraEditors.LookUpEdit lkpPaket;
        private DevExpress.XtraEditors.LabelControl lblBaslangic;
        private DevExpress.XtraEditors.DateEdit dtBaslangic;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}