namespace GymTakip.UI
{
    partial class OdemeEkleForm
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
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            lblTutar = new DevExpress.XtraEditors.LabelControl();
            spnTutar = new DevExpress.XtraEditors.SpinEdit();
            lblTur = new DevExpress.XtraEditors.LabelControl();
            cmbTur = new DevExpress.XtraEditors.ComboBoxEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblBilgi
            // 
            lblBilgi.Location = new Point(20, 20);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(18, 13);
            lblBilgi.TabIndex = 0;
            lblBilgi.Text = "bilgi";
            // 
            // lblTutar
            // 
            lblTutar.Location = new Point(20, 63);
            lblTutar.Name = "lblTutar";
            lblTutar.Size = new Size(26, 13);
            lblTutar.TabIndex = 1;
            lblTutar.Text = "Tutar";
            // 
            // spnTutar
            // 
            spnTutar.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnTutar.Location = new Point(130, 60);
            spnTutar.Name = "spnTutar";
            spnTutar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnTutar.Size = new Size(200, 20);
            spnTutar.TabIndex = 2;
            // 
            // lblTur
            // 
            lblTur.Location = new Point(20, 103);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(59, 13);
            lblTur.TabIndex = 3;
            lblTur.Text = "Ödeme Türü";
            // 
            // cmbTur
            // 
            cmbTur.Location = new Point(130, 100);
            cmbTur.Name = "cmbTur";
            cmbTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTur.Size = new Size(200, 20);
            cmbTur.TabIndex = 4;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(130, 150);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // OdemeEkleForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 218);
            Controls.Add(btnKaydet);
            Controls.Add(cmbTur);
            Controls.Add(lblTur);
            Controls.Add(spnTutar);
            Controls.Add(lblTutar);
            Controls.Add(lblBilgi);
            Name = "OdemeEkleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ödeme Al";
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.LabelControl lblTutar;
        private DevExpress.XtraEditors.SpinEdit spnTutar;
        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTur;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}