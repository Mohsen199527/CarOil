using CarOil.Shared;

namespace CarOil.Pages
{
    public partial class Customers_pg : DevExpress.XtraEditors.XtraUserControl
    {
        public Customers_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtCustomerName.DataBindings.Add(nameof(txtCustomerName.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Name), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCar.DataBindings.Add(nameof(slkpCar.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Car), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOil.DataBindings.Add(nameof(slkpOil.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Oil), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOilEdit.DataBindings.Add(nameof(slkpOilEdit.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Oil), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCarEdit.DataBindings.Add(nameof(slkpCarEdit.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Car), true, DataSourceUpdateMode.OnPropertyChanged);
            txtBarcode.DataBindings.Add(nameof(txtBarcode.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.BarCode), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPhoneNumber.DataBindings.Add(nameof(txtPhoneNumber.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Pnumber), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCustomerNameEdit.DataBindings.Add(nameof(txtCustomerNameEdit.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Name), true, DataSourceUpdateMode.OnPropertyChanged);
            txtBarCodeEdit.DataBindings.Add(nameof(txtBarCodeEdit.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.BarCode), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPnumberEdit.DataBindings.Add(nameof(txtPnumberEdit.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Pnumber), true, DataSourceUpdateMode.OnPropertyChanged);
            gridControl1.DataBindings.Add(nameof(gridControl1.DataSource), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Customers), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOil.DataBindings.Add(nameof(slkpOil.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOilEdit.DataBindings.Add(nameof(slkpOilEdit.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCarEdit.DataBindings.Add(nameof(slkpCarEdit.DataSource), MainServices.CarViewModel, nameof(MainServices.CarViewModel.Cars), true, DataSourceUpdateMode.OnPropertyChanged);
            gcGuidness.DataBindings.Add(nameof(gcGuidness.DataSource), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Guidnesses), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCurrentDistance.DataBindings.Add(nameof(txtCurrentDistance.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.CurrentDistance), true, DataSourceUpdateMode.OnPropertyChanged);
            txtChangeIn.DataBindings.Add(nameof(txtChangeIn.Text), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.NextChange), true, DataSourceUpdateMode.OnPropertyChanged);
            tglFilterReplace.DataBindings.Add(nameof(tglFilterReplace.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.FilterReplace), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCar.DataBindings.Add(nameof(slkpCar.DataSource), MainServices.CarViewModel, nameof(MainServices.CarViewModel.Cars), true, DataSourceUpdateMode.OnPropertyChanged);
            txtVINCode.DataBindings.Add(nameof(txtVINCode.EditValue), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.VIN), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            ButtonUI_BottomBar.ButtonClick += ButtonUI_BottomBar_ButtonClick;
            BackButtonUI_Edit.ButtonClick += BackButtonUI_Modify_ButtonClick;
            BackButtonUI_Save.ButtonClick += BackButtonUI_Save_ButtonClick;
            btnSave.Click += BtnSave_Click;
            btnModify.Click += BtnModify_Click;
            gridControl1.KeyDown += GridControl1_KeyDown;
            slkpCar.ButtonClick += lkpCar_ButtonClick;
            slkpOil.ButtonClick += SlkpOil_ButtonClick;
            slkpCarEdit.ButtonClick += lkpCarEdit_ButtonClick;
            btnGenerateBarcode.Click += BtnGenerateBarcode_Click;
            btnGenerateBarCodeEdit.Click += BtnGenerateBarcode_Click;
            gridView1.RowClick += GridView1_RowClick;
            BackButtonUI_Guidness.ButtonClick += BackButtonUI_Guidness_ButtonClick;
            btnNewChange.Click += BtnNewChange_Click;
            gvGuidness.RowClick += GvGuidness_RowClick;
            gridView1.CustomDrawCell += GridView_CustomDrawCell;
            gvGuidness.CustomDrawCell += GridView_CustomDrawCell;
            btnCarDetailPreview.Click += BtnCarDetailPreview_Click;   
        }

        private void BtnCarDetailPreview_Click(object? sender, EventArgs e)
        {
            new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, new Dialogs.CarDetailsPreview() { Dock = DockStyle.Fill }).ShowDialog();
        }

        private void GridView_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if ((string)e.Column.Tag == "cNo")
            {
                e.DisplayText = (e.RowHandle+1).ToString();
            }
        }

        private void GvGuidness_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.Clicks == 2)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.UpdateChange(gvGuidness.GetRow(gvGuidness.FocusedRowHandle)) { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void BtnNewChange_Click(object? sender, EventArgs e)
        {
            new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddChange(gridView1.GetRow(gridView1.FocusedRowHandle)) { Dock = DockStyle.Fill }).ShowDialog();
            MainServices.CustomerViewModel?.CustomerGuidness(gridView1.GetRow(gridView1.FocusedRowHandle));
        }

        private void BackButtonUI_Guidness_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            BackToMainPage();
        }

        private void SlkpOil_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddOils() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void GridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.Clicks == 2)
            {
                if (gridView1.GetRow(gridView1.FocusedRowHandle) is not null)
                {
                    MainServices.CustomerViewModel?.CustomerGuidness(gridView1.GetRow(gridView1.FocusedRowHandle));
                }
                navigationFrame1.SelectedPage = GuidnessPage;
            }
        }

        private void BtnGenerateBarcode_Click(object? sender, EventArgs e)
        {
            MainServices.CustomerViewModel?.GenerateBarCode();
        }

        private void lkpCarEdit_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddCars()).ShowDialog();
            }
        }

        private void lkpCar_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddCars() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void NavigateToEditPage()
        {
            if (gridView1.GetRow(gridView1.FocusedRowHandle) is not null)
            {
                MainServices.CustomerViewModel?.LoadCustomer(gridView1.GetRow(gridView1.FocusedRowHandle));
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
                await MainServices.CustomerViewModel?.Update();
                MainServices.CustomerViewModel.Clear();
                MainServices.CustomerViewModel.LoadRefreshSource();
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), "تم تعديل", MessageBoxButtons.OK).ShowDialog();
                BackToMainPage();
                gridControl1.RefreshDataSource();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), ex.Message, MessageBoxButtons.OK).ShowDialog();
            }
        }

        private void BackButtonUI_Save_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            BackToMainPage();
            MainServices.CustomerViewModel?.Clear();
        }

        private void BackButtonUI_Modify_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            BackToMainPage();
            MainServices.CustomerViewModel?.Clear();
        }

        private void BackToMainPage()
        {
            navigationFrame1.SelectedPage = gridViewPage;
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                await MainServices.CustomerViewModel?.Save();
                await MainServices.CustomerViewModel.CreateGuidness();
                MainServices.CustomerViewModel.Clear();
                MainServices.CustomerViewModel.LoadRefreshSource();
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), "تم الحفظ", MessageBoxButtons.OK).ShowDialog();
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
                case (Int16)Buttons.Guidness:
                    new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddChange(gridView1.GetRow(gridView1.FocusedRowHandle)) { Dock = DockStyle.Fill }).ShowDialog();
                    break;
                default:
                    break;
            }

        }

        private enum Buttons
        {
            Add = 1,
            Edit = 2,
            Guidness = 3,
        }

    }
}
