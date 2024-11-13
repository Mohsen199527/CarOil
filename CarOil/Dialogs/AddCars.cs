using CarOil.VieModel;

namespace CarOil.Dialogs
{
    public partial class AddCars : DevExpress.XtraEditors.XtraUserControl
    {
        public AddCars()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtMaker.DataBindings.Add(nameof(txtMaker.Text), MainServices.CarViewModel, nameof(MainServices.CarViewModel.Maker), true, DataSourceUpdateMode.OnPropertyChanged);
            txtModel.DataBindings.Add(nameof(txtModel.Text), MainServices.CarViewModel, nameof(MainServices.CarViewModel.Model), true, DataSourceUpdateMode.OnPropertyChanged);
            txtMotor.DataBindings.Add(nameof(txtMotor.Text), MainServices.CarViewModel, nameof(MainServices.CarViewModel.Motor), true, DataSourceUpdateMode.OnPropertyChanged);
            txtRecommendedViscosity.DataBindings.Add(nameof(txtRecommendedViscosity.Text), MainServices.CarViewModel, nameof(MainServices.CarViewModel.RecommendedViscosity), true, DataSourceUpdateMode.OnPropertyChanged);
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
                await MainServices.CarViewModel?.Save();
                MainServices.CarViewModel.Clear();
                MainServices.CarViewModel.LoadRefreshSource();
                MainServices.MainForm?.Refresh();
                ((DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog)this.Parent!).Close();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }

    }
}
