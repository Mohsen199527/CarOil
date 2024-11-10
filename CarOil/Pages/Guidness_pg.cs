namespace CarOil.Pages
{
    public partial class Guidness_pg : DevExpress.XtraEditors.XtraUserControl
    {
        public Guidness_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            slkpCustomers.DataBindings.Add(nameof(slkpCustomers.EditValue), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.Customer), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOils.DataBindings.Add(nameof(slkpOils.EditValue), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.Oil), true, DataSourceUpdateMode.OnPropertyChanged);
            txtNextChange.DataBindings.Add(nameof(txtNextChange.Text), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.NextChange), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCurrentDistance.DataBindings.Add(nameof(txtCurrentDistance.Text), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.CurrentDistance), true, DataSourceUpdateMode.OnPropertyChanged);
            gcGuidness.DataBindings.Add(nameof(gcGuidness.DataSource), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.Guidnesss), true, DataSourceUpdateMode.OnPropertyChanged);
            tglFilterReplace.DataBindings.Add(nameof(tglFilterReplace.EditValue), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.FilterReplace), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpCustomers.DataBindings.Add(nameof(slkpCustomers.DataSource), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Customers), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOils.DataBindings.Add(nameof(slkpOils.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOilEdit.DataBindings.Add(nameof(slkpOilEdit.DataSource), MainServices.OilViewModel, nameof(MainServices.OilViewModel.Oils), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpsCustomerEdit.DataBindings.Add(nameof(slkpsCustomerEdit.DataSource), MainServices.CustomerViewModel, nameof(MainServices.CustomerViewModel.Customers), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpsCustomerEdit.DataBindings.Add(nameof(slkpCustomers.EditValue), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.Customer), true, DataSourceUpdateMode.OnPropertyChanged);
            slkpOilEdit.DataBindings.Add(nameof(slkpOils.EditValue), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.Oil), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCurrentDistanceEdit.DataBindings.Add(nameof(txtCurrentDistanceEdit.Text), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.CurrentDistance), true, DataSourceUpdateMode.OnPropertyChanged);
            txtNextChangeEdit.DataBindings.Add(nameof(txtNextChangeEdit.Text), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.NextChange), true, DataSourceUpdateMode.OnPropertyChanged);
            tglFilterReplaceEdit.DataBindings.Add(nameof(tglFilterReplaceEdit.EditValue), MainServices.GuidnessViewModel, nameof(MainServices.GuidnessViewModel.FilterReplace), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            ButtonUI_BottomBar.ButtonClick += ButtonUI_BottomBar_ButtonClick;
            BackButtonUI_Save.ButtonClick += BackButtonUI_Save_ButtonClick;
            btnSave.Click += BtnSave_Click;
            gcGuidness.KeyDown += GridControl1_KeyDown;
            slkpCustomers.ButtonClick += slkpCustomers_ButtonClick;
            slkpOils.ButtonClick += SlkpOils_ButtonClick;
            repoBtnPrint.Click += RepoBtnPrint_Click;
            BackButtonUI_Edit.ButtonClick += BackButtonUI_Edit_ButtonClick;
            btnModifyEdit.Click += BtnModify_Click;
        }

        private void BackButtonUI_Edit_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            BackToMainPage();
            MainServices.GuidnessViewModel.Clear();
        }

        private void SlkpOils_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddOils() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void RepoBtnPrint_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Print Barcode Done");
        }

        private void lkpCarEdit_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddCustomers()).ShowDialog();
            }
        }

        private void slkpCustomers_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(((Form)this.Parent!.Parent!.Parent!), new Dialogs.AddCustomers() { Dock = DockStyle.Fill }).ShowDialog();
            }
        }

        private void NavigateToEditPage()
        {
            if (gvGuidness.GetRow(gvGuidness.FocusedRowHandle) is not null)
            {
                MainServices.GuidnessViewModel.LoadGuidness(gvGuidness.GetRow(gvGuidness.FocusedRowHandle));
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
                await MainServices.GuidnessViewModel.Update();
                MainServices.GuidnessViewModel.Clear();
                MainServices.GuidnessViewModel.LoadRefreshSource();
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
            MainServices.GuidnessViewModel.Clear();
        }

        private void BackButtonUI_Modify_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            BackToMainPage();
            MainServices.GuidnessViewModel.Clear();
        }

        private void BackToMainPage()
        {
            navigationFrame1.SelectedPage = gridViewPage;
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                await MainServices.GuidnessViewModel.Save();
                MainServices.GuidnessViewModel.Clear();
                MainServices.GuidnessViewModel.LoadRefreshSource();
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
