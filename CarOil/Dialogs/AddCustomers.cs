namespace CarOil.Dialogs
{
    public partial class AddCustomers : DevExpress.XtraEditors.XtraUserControl
    {
        public AddCustomers()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtBarcode.DataBindings.Add(nameof(txtBarcode.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.BarCode), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCustomerName.DataBindings.Add(nameof(txtCustomerName.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Name), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPhoneNumber.DataBindings.Add(nameof(txtPhoneNumber.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Pnumber), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCar.DataBindings.Add(nameof(slkpCar.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Car), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCar.DataBindings.Add(nameof(slkpCar.DataSource), MainServices.CarViewModel, nameof(MainServices.CarViewModel.Cars), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOil.DataBindings.Add(nameof(slkpOil.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Car), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOil.DataBindings.Add(nameof(slkpOil.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            slkpCar.ButtonClick += lkpCar_ButtonClick;
            btnGenerateBarcode.Click += BtnGenerateBarcode_Click;
        }

        private void BtnGenerateBarcode_Click(object? sender, EventArgs e)
        {
            MainServices.CustomerViewModel.GenerateBarCode();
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
                await MainServices.CustomerViewModel.Save();
                MainServices.CustomerViewModel.Clear();
                MainServices.CustomerViewModel.LoadRefreshSource();
                ((DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog)this.Parent!).Close();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }

        private void lkpCar_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, new Dialogs.AddCars() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

    }
}
