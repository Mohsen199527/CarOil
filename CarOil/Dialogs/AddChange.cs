    using CarOil.Shared;
using CarOil.VieModel;
using DevExpress.XtraBars.Docking2010.Views.WindowsUI;

namespace CarOil.Dialogs
{
    public partial class AddChange : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly ChangeOilViewModel viewModel = new ChangeOilViewModel();
        public AddChange(object customer)
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
            viewModel.LoadCustomer(customer);
        }

        private void InitBinding()
        {
            slkpCustomer.DataBindings.Add(nameof(slkpCustomer.DataSource), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Customers), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCurrentDistance.DataBindings.Add(nameof(txtCurrentDistance.Text), viewModel, nameof(viewModel.CurrentDistance), true, DataSourceUpdateMode.OnPropertyChanged);
            txtNextChange.DataBindings.Add(nameof(txtNextChange.Text), viewModel, nameof(viewModel.NextChange), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCustomer.DataBindings.Add(nameof(slkpCustomer.EditValue), viewModel, nameof(viewModel.Customer), true, DataSourceUpdateMode.OnPropertyChanged);
            tglFilterReplace.DataBindings.Add(nameof(tglFilterReplace.EditValue), viewModel, nameof(viewModel.FilterReplace), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOils.DataBindings.Add(nameof(slkpOils.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOils.DataBindings.Add(nameof(slkpOils.EditValue), viewModel, nameof(viewModel.Oil), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCustomerName.DataBindings.Add(nameof(txtCustomerName.Text), viewModel, nameof(viewModel.CustomerName), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPhoneNumber.DataBindings.Add(nameof(txtPhoneNumber.Text), viewModel, nameof(viewModel.PhoneNumber), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCarName.DataBindings.Add(nameof(txtCarName.Text), viewModel, nameof(viewModel.CarName), true, DataSourceUpdateMode.OnPropertyChanged);
            txtBarCode.DataBindings.Add(nameof(txtBarCode.Text), viewModel, nameof(viewModel.BarCode), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCars.DataBindings.Add(nameof(slkpCars.DataSource), viewModel, nameof(viewModel.CarDetails), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCars.DataBindings.Add(nameof(slkpCars.EditValue), viewModel, nameof(viewModel.Car), true, DataSourceUpdateMode.OnPropertyChanged);
            txtNation.DataBindings.Add(nameof(txtNation.Text), viewModel, nameof(viewModel.Notices), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            slkpCustomer.ButtonClick += SlkpCustomer_ButtonClick;
            slkpOils.EditValueChanging += SlkpOils_EditValueChanging;
            slkpOils.EditValueChanged += SlkpOils_EditValueChanged;
            slkpOils.ButtonClick += SlkpOils_ButtonClick;
            slkpCars.ButtonClick += SlkpCars_ButtonClick;
        }

        private void SlkpCars_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, new Dialogs.AddCustomerCar(viewModel.Customer!.ID) { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void SlkpOils_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, new Dialogs.AddOils() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void SlkpOils_EditValueChanged(object? sender, EventArgs e)
        {
            viewModel.UpdateOil((Oil)((DevExpress.XtraEditors.Controls.ChangingEventArgs)e).NewValue);
        }

        private void SlkpOils_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {
            if (new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, "هل تريد تغير الزيت لزبون", MessageBoxButtons.OKCancel).ShowDialog() != DialogResult.OK)
            {
                e.Cancel = true;
            }
        }

        private void SlkpCustomer_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, new Dialogs.AddCustomers() { Dock = DockStyle.Fill }).ShowDialog();
            }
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
                await viewModel.Save();
                viewModel.Clear();
                MainServices.GuidnessViewModel?.LoadRefreshSource();
                ((DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog)this.Parent!).Close();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }
    }
}
