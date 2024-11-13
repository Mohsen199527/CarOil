using CarOil.Shared;
using CarOil.VieModel;

namespace CarOil.Dialogs
{
    public partial class AddCustomerCar : DevExpress.XtraEditors.XtraUserControl
    {
        private AddCustomerCarViewModel viewModel = new AddCustomerCarViewModel();
        public AddCustomerCar(Guid customerID)
        {
            InitializeComponent();
            InitBinding();
            InitEvent();
            viewModel.LoadCustomerID(customerID);
        }

        private void InitBinding()
        {
            txtVINCode.DataBindings.Add(nameof(txtVINCode.Text), viewModel, nameof(viewModel.VIN), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCar.DataBindings.Add(nameof(slkpCar.DataSource), MainServices.CarViewModel, nameof(MainServices.CarViewModel.Cars), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOil.DataBindings.Add(nameof(slkpOil.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCar.DataBindings.Add(nameof(slkpCar.EditValue), viewModel, nameof(viewModel.Car), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOil.DataBindings.Add(nameof(slkpOil.EditValue), viewModel, nameof(viewModel.Oil), true, DataSourceUpdateMode.OnPropertyChanged);

        }
        private void InitEvent()
        {
            btnSave.Click += BtnSave_Click;
            btnBack.Click += BtnBack_Click;
            slkpCar.ButtonClick += SlkpCar_ButtonClick;
            slkpOil.ButtonClick += SlkpOil_ButtonClick;
        }

        private void SlkpOil_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)MainServices.MainForm!), new Dialogs.AddOils() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void SlkpCar_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)MainServices.MainForm!), new Dialogs.AddCars() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void BtnBack_Click(object? sender, EventArgs e)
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
                await viewModel.AddCarToCustomer();
                ((DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog)this.Parent!).Close();
               
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }
    }
}
