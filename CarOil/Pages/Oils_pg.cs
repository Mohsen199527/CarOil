using CarOil.Shared;

namespace CarOil.Pages
{
    public partial class Oils_pg : DevExpress.XtraEditors.XtraUserControl
    {
        public Oils_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtMaker.DataBindings.Add(nameof(txtMaker.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Maker), true, DataSourceUpdateMode.OnPropertyChanged);
            txtVelocity.DataBindings.Add(nameof(txtVelocity.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Velocity), true, DataSourceUpdateMode.OnPropertyChanged);
            txtChange.DataBindings.Add(nameof(txtChange.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Change), true, DataSourceUpdateMode.OnPropertyChanged);
            txtMakerEdit.DataBindings.Add(nameof(txtMakerEdit.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Maker), true, DataSourceUpdateMode.OnPropertyChanged);
            txtVelocityEdit.DataBindings.Add(nameof(txtVelocityEdit.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Velocity), true, DataSourceUpdateMode.OnPropertyChanged);
            txtChangeEdit.DataBindings.Add(nameof(txtChangeEdit.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Change), true, DataSourceUpdateMode.OnPropertyChanged);
            txtBarCode.DataBindings.Add(nameof(txtBarCode.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.BarCode), true, DataSourceUpdateMode.OnPropertyChanged);
            txtBarCodeEdit.DataBindings.Add(nameof(txtBarCodeEdit.Text), MainServices.OilViewModel, nameof(MainServices.OilViewModel.BarCode), true, DataSourceUpdateMode.OnPropertyChanged);
            gridControl1.DataBindings.Add(nameof(gridControl1.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            ButtonUI_BottomBar.ButtonClick += ButtonUI_BottomBar_ButtonClick;
            BackButtonUI_Modify.ButtonClick += BackButtonUI_Modify_ButtonClick;
            BackButtonUI_Save.ButtonClick += BackButtonUI_Save_ButtonClick;
            btnSave.Click += BtnSave_Click;
            btnModify.Click += BtnModify_Click;
            gridControl1.KeyDown += GridControl1_KeyDown;
            gridView1.CustomDrawCell += GridView1_CustomDrawCell;
        }

        private void GridView1_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if ((string)e.Column.Tag == "cNo")
            {
                e.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        private void NavigateToEditPage()
        {
            if (gridView1.GetRow(gridView1.FocusedRowHandle) is not null)
            {
                MainServices.OilViewModel.LoadOil(gridView1.GetRow(gridView1.FocusedRowHandle));
                navigationFrame1.SelectedPage = EditCustomerPage;
            }
        }

        private void GridControl1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                NavigateToEditPage();
            }
        }

        private async void BtnModify_Click(object? sender, EventArgs e)
        {
            try
            {
                await MainServices.OilViewModel.Update();
                MainServices.OilViewModel.UpdateCustomers();
                MainServices.OilViewModel.Clear();
                MainServices.OilViewModel.LoadRefreshSource();
                MainServices.CustomerViewModel.LoadRefreshSource();
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), "تم تعديل", MessageBoxButtons.OK).ShowDialog();
                BackToMainPage();
                Refresh();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }

        private void BackButtonUI_Save_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            BackToMainPage();
            MainServices.OilViewModel.Clear();
        }

        private void BackButtonUI_Modify_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            BackToMainPage();
            MainServices.OilViewModel.Clear();
        }

        private void BackToMainPage()
        {
            navigationFrame1.SelectedPage = gridViewPage;
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                await MainServices.OilViewModel.Save();
                MainServices.OilViewModel.Clear();
                MainServices.OilViewModel.LoadRefreshSource();
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), "تم الحفظ", MessageBoxButtons.OK).ShowDialog();
                Refresh();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }

        private void ButtonUI_BottomBar_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            switch ((Int16)e.Button.Properties.Tag)
            {
                case (Int16)Buttons.Add:
                    navigationFrame1.SelectedPage = AddCustomerPage;
                    break;
                case (Int16)Buttons.Edit:
                    NavigateToEditPage();
                    break;
                default:
                    break;
            }

        }

        private enum Buttons
        {
            Add = 1,
            Edit = 2,
        }
    }
}
