using DevExpress.LookAndFeel;
namespace CarOil
{
    public partial class MainView : DevExpress.XtraEditors.XtraForm
    {
        public MainView()
        {
            InitializeComponent();
            InitEvents();
            InitPages();           
        }

        private void InitMainService()
        {
            MainServices.MainForm = this;
        }

        private void InitPages()
        {
            CustomersPage.Controls.Add(new Pages.Customers_pg() { Dock = DockStyle.Fill });
            CarsPage.Controls.Add(new Pages.Cars_pg() { Dock = DockStyle.Fill });
            OilPage.Controls.Add(new Pages.Oils_pg() { Dock = DockStyle.Fill });
            GuidnessPage.Controls.Add(new Pages.Guidness_pg() { Dock = DockStyle.Fill });
        }

        private void InitEvents()
        {
            windowsuiButtonPanel1.ButtonClick += WindowsuiButtonPanel1_ButtonClick;
        }


        private void WindowsuiButtonPanel1_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            switch ((Int16)e.Button.Properties.Tag)
            {
                case (Int16)Page.Customers:
                    navigationFrame1.SelectedPage = CustomersPage;
                    break;
                case (Int16)Page.Guidance:
                    navigationFrame1.SelectedPage = GuidnessPage;
                    break;
                case (Int16)Page.Cars:
                    navigationFrame1.SelectedPage = CarsPage;
                    break;
                case (Int16)Page.Oils:
                    navigationFrame1.SelectedPage = OilPage;
                    break;
                case (Int16)Page.Main:
                    navigationFrame1.SelectedPage = MainPage;
                    break;
                case (Int16)Page.Setting:
                    new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, new Dialogs.SettingDlg() { Dock = DockStyle.Fill }).ShowDialog();
                    break;
                default:
                    break;
            }
        }

        private enum Page
        {
            Customers = 1,
            Guidance = 2,
            Cars = 3,
            Oils = 4,
            Main = 5,
            Setting = 6,
        }
    }
}