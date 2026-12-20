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
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            labelControl8 = new DevExpress.XtraEditors.LabelControl();
            labelControl9 = new DevExpress.XtraEditors.LabelControl();
            txtEmail = new DevExpress.XtraEditors.TextEdit();
            cmbCinsiyet = new DevExpress.XtraEditors.ComboBoxEdit();
            spnBoy = new DevExpress.XtraEditors.SpinEdit();
            spnKilo = new DevExpress.XtraEditors.SpinEdit();
            cmbHedef = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEmail.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnBoy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnKilo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbHedef.Properties).BeginInit();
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
            btnKaydet.Location = new Point(130, 390);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // labelControl5
            // 
            labelControl5.Location = new Point(20, 183);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new Size(24, 13);
            labelControl5.TabIndex = 10;
            labelControl5.Text = "Email";
            // 
            // labelControl6
            // 
            labelControl6.Location = new Point(20, 223);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new Size(38, 13);
            labelControl6.TabIndex = 11;
            labelControl6.Text = "Cinsiyet";
            // 
            // labelControl7
            // 
            labelControl7.Location = new Point(20, 263);
            labelControl7.Name = "labelControl7";
            labelControl7.Size = new Size(42, 13);
            labelControl7.TabIndex = 12;
            labelControl7.Text = "Boy (cm)";
            // 
            // labelControl8
            // 
            labelControl8.Location = new Point(20, 303);
            labelControl8.Name = "labelControl8";
            labelControl8.Size = new Size(38, 13);
            labelControl8.TabIndex = 13;
            labelControl8.Text = "Kilo (kg)";
            // 
            // labelControl9
            // 
            labelControl9.Location = new Point(20, 343);
            labelControl9.Name = "labelControl9";
            labelControl9.Size = new Size(30, 13);
            labelControl9.TabIndex = 14;
            labelControl9.Text = "Hedef";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(130, 180);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 20);
            txtEmail.TabIndex = 15;
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.EditValue = "";
            cmbCinsiyet.Location = new Point(130, 220);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCinsiyet.Properties.Items.AddRange(new object[] { "Erkek", "Kadın" });
            cmbCinsiyet.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbCinsiyet.Size = new Size(200, 20);
            cmbCinsiyet.TabIndex = 16;
            // 
            // spnBoy
            // 
            spnBoy.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnBoy.Location = new Point(130, 260);
            spnBoy.Name = "spnBoy";
            spnBoy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnBoy.Size = new Size(200, 20);
            spnBoy.TabIndex = 17;
            // 
            // spnKilo
            // 
            spnKilo.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnKilo.Location = new Point(130, 300);
            spnKilo.Name = "spnKilo";
            spnKilo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnKilo.Size = new Size(200, 20);
            spnKilo.TabIndex = 18;
            // 
            // cmbHedef
            // 
            cmbHedef.Location = new Point(130, 340);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbHedef.Properties.Items.AddRange(new object[] { "Kilo vermek", "Kas kazanmak ", "Formda kalmak" });
            cmbHedef.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbHedef.Size = new Size(200, 20);
            cmbHedef.TabIndex = 19;
            // 
            // UyeEkleForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 448);
            Controls.Add(cmbHedef);
            Controls.Add(spnKilo);
            Controls.Add(spnBoy);
            Controls.Add(cmbCinsiyet);
            Controls.Add(txtEmail);
            Controls.Add(labelControl9);
            Controls.Add(labelControl8);
            Controls.Add(labelControl7);
            Controls.Add(labelControl6);
            Controls.Add(labelControl5);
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
            ((System.ComponentModel.ISupportInitialize)txtEmail.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnBoy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnKilo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbHedef.Properties).EndInit();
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
        private DevExpress.XtraEditors.DateEdit dtDogumTarihi;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.TextEdit txtEmail;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCinsiyet;
        private DevExpress.XtraEditors.SpinEdit spnBoy;
        private DevExpress.XtraEditors.SpinEdit spnKilo;
        private DevExpress.XtraEditors.ComboBoxEdit cmbHedef;
    }
}