namespace CarOil.Dialogs
{
    partial class AddCustomers
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddCustomers));
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            slkpOil = new CustomControls.CustomSearchLookupEdit();
            searchLookUpEdit2View = new DevExpress.XtraGrid.Views.Grid.GridView();
            cOilID = new DevExpress.XtraGrid.Columns.GridColumn();
            cOilMaker = new DevExpress.XtraGrid.Columns.GridColumn();
            cOilVelocity = new DevExpress.XtraGrid.Columns.GridColumn();
            cOilDistance = new DevExpress.XtraGrid.Columns.GridColumn();
            slkpCar = new CustomControls.CustomSearchLookupEdit();
            searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            cCarID = new DevExpress.XtraGrid.Columns.GridColumn();
            cCarMaker = new DevExpress.XtraGrid.Columns.GridColumn();
            cCarModel = new DevExpress.XtraGrid.Columns.GridColumn();
            cCarMotor = new DevExpress.XtraGrid.Columns.GridColumn();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            txtCustomerName = new DevExpress.XtraEditors.TextEdit();
            txtPhoneNumber = new DevExpress.XtraEditors.TextEdit();
            txtBarcode = new DevExpress.XtraEditors.TextEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnGenerateBarcode = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem9 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)slkpOil.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit2View).BeginInit();
            ((System.ComponentModel.ISupportInitialize)slkpCar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit1View).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtCustomerName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPhoneNumber.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtBarcode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem8).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(slkpOil);
            layoutControl1.Controls.Add(slkpCar);
            layoutControl1.Controls.Add(btnCancel);
            layoutControl1.Controls.Add(txtCustomerName);
            layoutControl1.Controls.Add(txtPhoneNumber);
            layoutControl1.Controls.Add(txtBarcode);
            layoutControl1.Controls.Add(btnSave);
            layoutControl1.Controls.Add(btnGenerateBarcode);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 0);
            layoutControl1.Margin = new Padding(0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(595, 537);
            layoutControl1.TabIndex = 1;
            layoutControl1.Text = "layoutControl1";
            // 
            // slkpOil
            // 
            slkpOil.DataSource = resources.GetObject("slkpOil.DataSource");
            slkpOil.Location = new Point(75, 282);
            slkpOil.Name = "slkpOil";
            slkpOil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            slkpOil.Properties.DataSource = resources.GetObject("slkpOil.Properties.DataSource");
            slkpOil.Properties.NullText = "";
            slkpOil.Properties.PopupView = searchLookUpEdit2View;
            slkpOil.Size = new Size(425, 62);
            slkpOil.StyleController = layoutControl1;
            slkpOil.TabIndex = 4;
            // 
            // searchLookUpEdit2View
            // 
            searchLookUpEdit2View.ColumnPanelRowHeight = 0;
            searchLookUpEdit2View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cOilID, cOilMaker, cOilVelocity, cOilDistance });
            searchLookUpEdit2View.DetailHeight = 320;
            searchLookUpEdit2View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            searchLookUpEdit2View.FooterPanelHeight = 0;
            searchLookUpEdit2View.GroupRowHeight = 0;
            searchLookUpEdit2View.LevelIndent = 0;
            searchLookUpEdit2View.Name = "searchLookUpEdit2View";
            searchLookUpEdit2View.OptionsSelection.EnableAppearanceFocusedCell = false;
            searchLookUpEdit2View.OptionsView.ShowGroupPanel = false;
            searchLookUpEdit2View.OptionsView.ShowIndicator = false;
            searchLookUpEdit2View.PreviewIndent = 0;
            searchLookUpEdit2View.RowHeight = 0;
            searchLookUpEdit2View.ViewCaptionHeight = 0;
            // 
            // cOilID
            // 
            cOilID.Caption = "ID";
            cOilID.FieldName = "ID";
            cOilID.MinWidth = 17;
            cOilID.Name = "cOilID";
            cOilID.Width = 62;
            // 
            // cOilMaker
            // 
            cOilMaker.Caption = "شركة الصنع";
            cOilMaker.FieldName = "Maker";
            cOilMaker.MinWidth = 17;
            cOilMaker.Name = "cOilMaker";
            cOilMaker.Visible = true;
            cOilMaker.VisibleIndex = 0;
            cOilMaker.Width = 465;
            // 
            // cOilVelocity
            // 
            cOilVelocity.Caption = "اللزوجة";
            cOilVelocity.FieldName = "Velocity";
            cOilVelocity.MinWidth = 17;
            cOilVelocity.Name = "cOilVelocity";
            cOilVelocity.Visible = true;
            cOilVelocity.VisibleIndex = 1;
            cOilVelocity.Width = 418;
            // 
            // cOilDistance
            // 
            cOilDistance.Caption = "مسافة الاستبدال";
            cOilDistance.FieldName = "Change";
            cOilDistance.MinWidth = 17;
            cOilDistance.Name = "cOilDistance";
            cOilDistance.Visible = true;
            cOilDistance.VisibleIndex = 2;
            cOilDistance.Width = 373;
            // 
            // slkpCar
            // 
            slkpCar.DataSource = resources.GetObject("slkpCar.DataSource");
            slkpCar.Location = new Point(75, 216);
            slkpCar.Name = "slkpCar";
            slkpCar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            slkpCar.Properties.DataSource = resources.GetObject("slkpCar.Properties.DataSource");
            slkpCar.Properties.NullText = "";
            slkpCar.Properties.PopupView = searchLookUpEdit1View;
            slkpCar.Size = new Size(425, 62);
            slkpCar.StyleController = layoutControl1;
            slkpCar.TabIndex = 3;
            // 
            // searchLookUpEdit1View
            // 
            searchLookUpEdit1View.ColumnPanelRowHeight = 0;
            searchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cCarID, cCarMaker, cCarModel, cCarMotor });
            searchLookUpEdit1View.DetailHeight = 320;
            searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            searchLookUpEdit1View.FooterPanelHeight = 0;
            searchLookUpEdit1View.GroupRowHeight = 0;
            searchLookUpEdit1View.LevelIndent = 0;
            searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            searchLookUpEdit1View.OptionsView.ShowIndicator = false;
            searchLookUpEdit1View.PreviewIndent = 0;
            searchLookUpEdit1View.RowHeight = 0;
            searchLookUpEdit1View.ViewCaptionHeight = 0;
            // 
            // cCarID
            // 
            cCarID.Caption = "ID";
            cCarID.FieldName = "ID";
            cCarID.MinWidth = 17;
            cCarID.Name = "cCarID";
            cCarID.OptionsColumn.AllowEdit = false;
            cCarID.Width = 62;
            // 
            // cCarMaker
            // 
            cCarMaker.Caption = "شركة الصنع";
            cCarMaker.FieldName = "Name";
            cCarMaker.MinWidth = 17;
            cCarMaker.Name = "cCarMaker";
            cCarMaker.OptionsColumn.AllowEdit = false;
            cCarMaker.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.True;
            cCarMaker.Visible = true;
            cCarMaker.VisibleIndex = 0;
            cCarMaker.Width = 462;
            // 
            // cCarModel
            // 
            cCarModel.Caption = "موديل";
            cCarModel.FieldName = "Model";
            cCarModel.MinWidth = 17;
            cCarModel.Name = "cCarModel";
            cCarModel.OptionsColumn.AllowEdit = false;
            cCarModel.Visible = true;
            cCarModel.VisibleIndex = 1;
            cCarModel.Width = 442;
            // 
            // cCarMotor
            // 
            cCarMotor.Caption = "محرك";
            cCarMotor.FieldName = "Motor";
            cCarMotor.MinWidth = 17;
            cCarMotor.Name = "cCarMotor";
            cCarMotor.OptionsColumn.AllowEdit = false;
            cCarMotor.Visible = true;
            cCarMotor.VisibleIndex = 2;
            cCarMotor.Width = 313;
            // 
            // btnCancel
            // 
            btnCancel.Appearance.BackColor = Color.DarkOrange;
            btnCancel.Appearance.Options.UseBackColor = true;
            btnCancel.Location = new Point(184, 414);
            btnCancel.Margin = new Padding(0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 62);
            btnCancel.StyleController = layoutControl1;
            btnCancel.TabIndex = 7;
            btnCancel.Text = "الغاء";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(75, 84);
            txtCustomerName.Margin = new Padding(0);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(425, 62);
            txtCustomerName.StyleController = layoutControl1;
            txtCustomerName.TabIndex = 0;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(75, 150);
            txtPhoneNumber.Margin = new Padding(0);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(425, 62);
            txtPhoneNumber.StyleController = layoutControl1;
            txtPhoneNumber.TabIndex = 2;
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(132, 348);
            txtBarcode.Margin = new Padding(0);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Properties.AdvancedModeOptions.UseDirectXPaint = DevExpress.Utils.DefaultBoolean.True;
            txtBarcode.Properties.EditValueChangedDelay = 1000;
            txtBarcode.Properties.ReadOnly = true;
            txtBarcode.Size = new Size(368, 62);
            txtBarcode.StyleController = layoutControl1;
            txtBarcode.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.Appearance.BackColor = Color.DarkOrange;
            btnSave.Appearance.Options.UseBackColor = true;
            btnSave.Location = new Point(75, 414);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(97, 62);
            btnSave.StyleController = layoutControl1;
            btnSave.TabIndex = 8;
            btnSave.Text = "حفظ";
            // 
            // btnGenerateBarcode
            // 
            btnGenerateBarcode.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btnGenerateBarcode.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGenerateBarcode.ImageOptions.SvgImage");
            btnGenerateBarcode.Location = new Point(75, 348);
            btnGenerateBarcode.Name = "btnGenerateBarcode";
            btnGenerateBarcode.Size = new Size(48, 60);
            btnGenerateBarcode.StyleController = layoutControl1;
            btnGenerateBarcode.TabIndex = 6;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, layoutControlItem4, emptySpaceItem1, layoutControlItem3, emptySpaceItem3, emptySpaceItem9, layoutControlItem6, emptySpaceItem2, emptySpaceItem4, layoutControlItem7, layoutControlItem5, layoutControlItem8 });
            Root.Name = "Root";
            Root.Size = new Size(595, 537);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = txtCustomerName;
            layoutControlItem1.Location = new Point(65, 73);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(514, 66);
            layoutControlItem1.Text = "اسم الزبون";
            layoutControlItem1.TextSize = new Size(75, 32);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = txtPhoneNumber;
            layoutControlItem2.Location = new Point(65, 139);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(514, 66);
            layoutControlItem2.Text = "رقم الهاتف";
            layoutControlItem2.TextSize = new Size(75, 32);
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = btnSave;
            layoutControlItem4.Location = new Point(65, 403);
            layoutControlItem4.MinSize = new Size(101, 66);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new Size(101, 66);
            layoutControlItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem4.TextSize = new Size(0, 0);
            layoutControlItem4.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(65, 0);
            emptySpaceItem1.MaxSize = new Size(0, 73);
            emptySpaceItem1.MinSize = new Size(22, 73);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(514, 73);
            emptySpaceItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = txtBarcode;
            layoutControlItem3.Location = new Point(117, 337);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Padding = new DevExpress.XtraLayout.Utils.Padding(7, 2, 2, 2);
            layoutControlItem3.Size = new Size(462, 66);
            layoutControlItem3.Text = "باركود";
            layoutControlItem3.TextSize = new Size(75, 32);
            // 
            // emptySpaceItem3
            // 
            emptySpaceItem3.AllowHotTrack = false;
            emptySpaceItem3.Location = new Point(273, 403);
            emptySpaceItem3.MinSize = new Size(43, 8);
            emptySpaceItem3.Name = "emptySpaceItem3";
            emptySpaceItem3.Size = new Size(306, 66);
            emptySpaceItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem3.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem9
            // 
            emptySpaceItem9.AllowHotTrack = false;
            emptySpaceItem9.Location = new Point(65, 469);
            emptySpaceItem9.Name = "emptySpaceItem9";
            emptySpaceItem9.Size = new Size(514, 50);
            emptySpaceItem9.TextSize = new Size(0, 0);
            // 
            // layoutControlItem6
            // 
            layoutControlItem6.Control = btnGenerateBarcode;
            layoutControlItem6.Location = new Point(65, 337);
            layoutControlItem6.MaxSize = new Size(52, 64);
            layoutControlItem6.MinSize = new Size(52, 64);
            layoutControlItem6.Name = "layoutControlItem6";
            layoutControlItem6.Size = new Size(52, 66);
            layoutControlItem6.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem6.TextSize = new Size(0, 0);
            layoutControlItem6.TextVisible = false;
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.AllowHotTrack = false;
            emptySpaceItem2.Location = new Point(0, 0);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(65, 519);
            emptySpaceItem2.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem4
            // 
            emptySpaceItem4.AllowHotTrack = false;
            emptySpaceItem4.Location = new Point(166, 403);
            emptySpaceItem4.MaxSize = new Size(8, 60);
            emptySpaceItem4.MinSize = new Size(8, 60);
            emptySpaceItem4.Name = "emptySpaceItem4";
            emptySpaceItem4.Size = new Size(8, 66);
            emptySpaceItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem4.TextSize = new Size(0, 0);
            // 
            // layoutControlItem7
            // 
            layoutControlItem7.Control = btnCancel;
            layoutControlItem7.Location = new Point(174, 403);
            layoutControlItem7.MinSize = new Size(99, 66);
            layoutControlItem7.Name = "layoutControlItem7";
            layoutControlItem7.Size = new Size(99, 66);
            layoutControlItem7.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem7.TextSize = new Size(0, 0);
            layoutControlItem7.TextVisible = false;
            // 
            // layoutControlItem5
            // 
            layoutControlItem5.Control = slkpCar;
            layoutControlItem5.Location = new Point(65, 205);
            layoutControlItem5.Name = "layoutControlItem5";
            layoutControlItem5.Size = new Size(514, 66);
            layoutControlItem5.Text = "السيارة";
            layoutControlItem5.TextSize = new Size(75, 32);
            // 
            // layoutControlItem8
            // 
            layoutControlItem8.Control = slkpOil;
            layoutControlItem8.Location = new Point(65, 271);
            layoutControlItem8.Name = "layoutControlItem8";
            layoutControlItem8.Size = new Size(514, 66);
            layoutControlItem8.Text = "الزيت";
            layoutControlItem8.TextSize = new Size(75, 32);
            // 
            // AddCustomers
            // 
            AutoScaleDimensions = new SizeF(10F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl1);
            Margin = new Padding(5, 7, 5, 7);
            Name = "AddCustomers";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(595, 537);
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)slkpOil.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit2View).EndInit();
            ((System.ComponentModel.ISupportInitialize)slkpCar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit1View).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtCustomerName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPhoneNumber.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtBarcode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem9).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem7).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem8).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.TextEdit txtCustomerName;
        private DevExpress.XtraEditors.TextEdit txtPhoneNumber;
        private DevExpress.XtraEditors.TextEdit txtBarcode;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnGenerateBarcode;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem9;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private CustomControls.CustomSearchLookupEdit slkpOil;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit2View;
        private CustomControls.CustomSearchLookupEdit slkpCar;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn cCarID;
        private DevExpress.XtraGrid.Columns.GridColumn cCarMaker;
        private DevExpress.XtraGrid.Columns.GridColumn cCarModel;
        private DevExpress.XtraGrid.Columns.GridColumn cCarMotor;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraGrid.Columns.GridColumn cOilID;
        private DevExpress.XtraGrid.Columns.GridColumn cOilMaker;
        private DevExpress.XtraGrid.Columns.GridColumn cOilVelocity;
        private DevExpress.XtraGrid.Columns.GridColumn cOilDistance;
    }
}
