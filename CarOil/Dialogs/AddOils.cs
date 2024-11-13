namespace CarOil.Dialogs
{
    public partial class AddOils : DevExpress.XtraEditors.XtraUserControl
    {
        public AddOils()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtMaker.DataBindings.Add(nameof(txtMaker.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Maker), true, DataSourceUpdateMode.OnPropertyChanged);
            txtChange.DataBindings.Add(nameof(txtChange.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Change), true, DataSourceUpdateMode.OnPropertyChanged);
            txtVelocity.DataBindings.Add(nameof(txtVelocity.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Velocity), true, DataSourceUpdateMode.OnPropertyChanged);
            txtBarcode.DataBindings.Add(nameof(txtBarcode.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.BarCode), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            try
            {
                ((DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog)this.Parent!).Close();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                await MainServices.OilViewModel.Save();
                MainServices.OilViewModel.Clear();
                MainServices.OilViewModel.LoadRefreshSource();
                ((DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog)this.Parent!).Close();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }
    }
}
