using GymTakip.Business;
namespace GymTakip.UI
{
    public partial class Form1 : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public Form1()
        {
            InitializeComponent();
            gridControl1.DataSource = new UyeService().Listele();
        }

       

        private void btnYeniUye_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var form = new UyeEkleForm();
            form.ShowDialog();
            gridControl1.DataSource = new UyeService().Listele();
        }
    }
}
