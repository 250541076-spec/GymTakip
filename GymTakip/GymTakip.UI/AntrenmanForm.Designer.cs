namespace GymTakip.UI
{
    partial class AntrenmanForm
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
            memSonuc = new DevExpress.XtraEditors.MemoEdit();
            btnOner = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)memSonuc.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblUye
            // 
            lblUye.Location = new Point(20, 20);
            lblUye.Name = "lblUye";
            lblUye.Size = new Size(18, 13);
            lblUye.TabIndex = 0;
            lblUye.Text = "üye";
            // 
            // memSonuc
            // 
            memSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            memSonuc.Location = new Point(20, 50);
            memSonuc.Name = "memSonuc";
            memSonuc.Size = new Size(740, 540);
            memSonuc.TabIndex = 1;
            // 
            // btnOner
            // 
            btnOner.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOner.Location = new Point(20, 605);
            btnOner.Name = "btnOner";
            btnOner.Size = new Size(120, 30);
            btnOner.TabIndex = 2;
            btnOner.Text = "Öneri Al";
            btnOner.Click += btnOner_Click;
            // 
            // AntrenmanForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 668);
            Controls.Add(btnOner);
            Controls.Add(memSonuc);
            Controls.Add(lblUye);
            Name = "AntrenmanForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Antrenman Öner";
            ((System.ComponentModel.ISupportInitialize)memSonuc.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblUye;
        private DevExpress.XtraEditors.MemoEdit memSonuc;
        private DevExpress.XtraEditors.SimpleButton btnOner;
    }
}