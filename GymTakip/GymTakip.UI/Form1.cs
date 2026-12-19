using GymTakip.Business;
namespace GymTakip.UI
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        public Form1()
        {
            InitializeComponent();
            gridControl1.DataSource = new UyeService().Listele();
        }

        private void btnYeniUye_Click(object sender, EventArgs e)
        {
            var form = new UyeEkleForm();
            form.ShowDialog();
            gridControl1.DataSource = new UyeService().Listele();

        }
    }
}
