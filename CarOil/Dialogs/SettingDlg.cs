using CarOil.VieModel;
using DevExpress.XtraEditors;

namespace CarOil.Dialogs
{
    public partial class SettingDlg : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly SettingsViewModel viewModel = new SettingsViewModel();
        public SettingDlg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtBackupPath.DataBindings.Add(nameof(txtBackupPath.Text), viewModel, nameof(viewModel.BackupPath), true, DataSourceUpdateMode.OnPropertyChanged);
            txtGiftAfter.DataBindings.Add(nameof(txtGiftAfter.Text), viewModel, nameof(viewModel.GiftAfter), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPath.DataBindings.Add(nameof(txtPath.Text), viewModel, nameof(viewModel.Path), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            btnCancel.Click += BtnCancel_Click;
            btnSave.Click += BtnSave_Click;
            btnBackupPath.Click += BtnBackupPath_Click;
            btnPath.Click += BtnPath_Click;
        }

        private void BtnPath_Click(object? sender, EventArgs e)
        {
            var xdlg = new XtraFolderBrowserDialog();
            if (xdlg.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = xdlg.SelectedPath;
            }
        }

        private void BtnBackupPath_Click(object? sender, EventArgs e)
        {
            var xdlg = new XtraFolderBrowserDialog();
            if (xdlg.ShowDialog() == DialogResult.OK)
            {
                txtBackupPath.Text = xdlg.SelectedPath;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                viewModel.Save();
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, "تم الحفظ", MessageBoxButtons.OK).ShowDialog();
            }
            catch (Exception ex)
            {
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(MainServices.MainForm, ex.Message, MessageBoxButtons.OK).ShowDialog();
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
    }
}
