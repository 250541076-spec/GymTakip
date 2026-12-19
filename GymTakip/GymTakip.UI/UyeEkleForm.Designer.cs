namespace GymTakip.UI
{
    partial class UyeEkleForm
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
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            dtDogumTarihi = new DevExpress.XtraEditors.DateEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties.CalendarTimeProperties).BeginInit();
            SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Location = new Point(20, 23);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(13, 13);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(130, 20);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(200, 20);
            txtAd.TabIndex = 1;
            // 
            // labelControl2
            // 
            labelControl2.Location = new Point(20, 63);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(30, 13);
            labelControl2.TabIndex = 2;
            labelControl2.Text = "Soyad";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(130, 60);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(200, 20);
            txtSoyad.TabIndex = 3;
            // 
            // labelControl3
            // 
            labelControl3.Location = new Point(20, 103);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new Size(36, 13);
            labelControl3.TabIndex = 4;
            labelControl3.Text = "Telefon";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(130, 100);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(200, 20);
            txtTelefon.TabIndex = 5;
            // 
            // labelControl4
            // 
            labelControl4.Location = new Point(20, 143);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new Size(62, 13);
            labelControl4.TabIndex = 6;
            labelControl4.Text = "Doğum Tarihi";
            // 
            // dtDogumTarihi
            // 
            dtDogumTarihi.EditValue = null;
            dtDogumTarihi.Location = new Point(130, 140);
            dtDogumTarihi.Name = "dtDogumTarihi";
            dtDogumTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDogumTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDogumTarihi.Size = new Size(200, 20);
            dtDogumTarihi.TabIndex = 8;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(130, 190);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            // 
            // UyeEkleForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 268);
            Controls.Add(btnKaydet);
            Controls.Add(dtDogumTarihi);
            Controls.Add(labelControl4);
            Controls.Add(txtTelefon);
            Controls.Add(labelControl3);
            Controls.Add(txtSoyad);
            Controls.Add(labelControl2);
            Controls.Add(txtAd);
            Controls.Add(labelControl1);
            Name = "UyeEkleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni Üye";
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit txtDogumTarihi;
        private DevExpress.XtraEditors.DateEdit dtDogumTarihi;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.DateEdit dateEdit2;
    }
}