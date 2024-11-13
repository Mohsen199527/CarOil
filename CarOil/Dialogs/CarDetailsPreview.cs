using CarOil.Shared;

namespace CarOil.Dialogs
{
    public partial class CarDetailsPreview : DevExpress.XtraEditors.XtraUserControl
    {

        public CarDetailsPreview()
        {
            InitializeComponent();
            InitBinding();
            InitEvent();
        }

        private void InitBinding()
        {
            gridControl1.DataBindings.Add(nameof(gridControl1.DataSource), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.CarDetails), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            btnAddCar.Click += BtnAddCar_Click;
            btnBack.Click += BtnBack_Click;
            gridView1.RowCellClick += GridView1_RowCellClick;
        }

        private void GridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Column.Name == cDelete.Name)
            {
                if (new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, "هل تريد حذف السيارة من الزبون لزبون", MessageBoxButtons.OKCancel).ShowDialog() == DialogResult.OK)
                {
                    gridView1.DeleteRow(e.RowHandle);
                }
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

        private void BtnAddCar_Click(object? sender, EventArgs e)
        {
            new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, new Dialogs.AddCustomerCar(MainServices.CustomerViewModel.ID) { Dock = DockStyle.Fill }).ShowDialog();
            gridControl1.RefreshDataSource();
            gridControl1.Refresh();
        }
    }
}
