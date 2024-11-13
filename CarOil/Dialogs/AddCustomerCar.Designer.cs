namespace CarOil.Dialogs
{
    partial class AddCustomerCar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddCustomerCar));
            layoutControl2 = new DevExpress.XtraLayout.LayoutControl();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            slkpOil = new CustomControls.CustomSearchLookupEdit();
            searchLookUpEdit2View = new DevExpress.XtraGrid.Views.Grid.GridView();
            cOilID = new DevExpress.XtraGrid.Columns.GridColumn();
            cOilMaker = new DevExpress.XtraGrid.Columns.GridColumn();
            cOilVelocity = new DevExpress.XtraGrid.Columns.GridColumn();
            cOilChange = new DevExpress.XtraGrid.Columns.GridColumn();
            cOilBarCode = new DevExpress.XtraGrid.Columns.GridColumn();
            txtVINCode = new DevExpress.XtraEditors.TextEdit();
            slkpCar = new CustomControls.CustomSearchLookupEdit();
            searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            cCarID = new DevExpress.XtraGrid.Columns.GridColumn();
            cCarMaker = new DevExpress.XtraGrid.Columns.GridColumn();
            cCarModel = new DevExpress.XtraGrid.Columns.GridColumn();
            cCarMotor = new DevExpress.XtraGrid.Columns.GridColumn();
            btnBack = new DevExpress.XtraEditors.SimpleButton();
            layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem8 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem10 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl2).BeginInit();
            layoutControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)slkpOil.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit2View).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtVINCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)slkpCar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit1View).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).BeginInit();
            SuspendLayout();
            // 
            // layoutControl2
            // 
            layoutControl2.Controls.Add(btnSave);
            layoutControl2.Controls.Add(slkpOil);
            layoutControl2.Controls.Add(txtVINCode);
            layoutControl2.Controls.Add(slkpCar);
            layoutControl2.Controls.Add(btnBack);
            layoutControl2.Dock = DockStyle.Fill;
            layoutControl2.Location = new Point(0, 0);
            layoutControl2.Margin = new Padding(0);
            layoutControl2.Name = "layoutControl2";
            layoutControl2.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl2.Root = layoutControlGroup1;
            layoutControl2.Size = new Size(538, 385);
            layoutControl2.TabIndex = 3;
            layoutControl2.Text = "layoutControl2";
            // 
            // btnSave
            // 
            btnSave.Appearance.BackColor = Color.DarkOrange;
            btnSave.Appearance.Options.UseBackColor = true;
            btnSave.Location = new Point(62, 283);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(116, 62);
            btnSave.StyleController = layoutControl2;
            btnSave.TabIndex = 5;
            btnSave.Text = "حفظ";
            // 
            // slkpOil
            // 
            slkpOil.DataSource = resources.GetObject("slkpOil.DataSource");
            slkpOil.Location = new Point(62, 217);
            slkpOil.Margin = new Padding(2);
            slkpOil.Name = "slkpOil";
            slkpOil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Plus) });
            slkpOil.Properties.DataSource = resources.GetObject("slkpOil.Properties.DataSource");
            slkpOil.Properties.DisplayMember = "FullName";
            slkpOil.Properties.NullText = "";
            slkpOil.Properties.PopupView = searchLookUpEdit2View;
            slkpOil.Properties.ShowClearButton = false;
            slkpOil.Properties.ValueMember = "Object";
            slkpOil.Size = new Size(378, 62);
            slkpOil.StyleController = layoutControl2;
            slkpOil.TabIndex = 3;
            // 
            // searchLookUpEdit2View
            // 
            searchLookUpEdit2View.ColumnPanelRowHeight = 0;
            searchLookUpEdit2View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cOilID, cOilMaker, cOilVelocity, cOilChange, cOilBarCode });
            searchLookUpEdit2View.DetailHeight = 320;
            searchLookUpEdit2View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            searchLookUpEdit2View.FooterPanelHeight = 0;
            searchLookUpEdit2View.GroupRowHeight = 0;
            searchLookUpEdit2View.Name = "searchLookUpEdit2View";
            searchLookUpEdit2View.OptionsSelection.EnableAppearanceFocusedCell = false;
            searchLookUpEdit2View.OptionsView.ShowGroupPanel = false;
            searchLookUpEdit2View.OptionsView.ShowIndicator = false;
            searchLookUpEdit2View.RowHeight = 0;
            searchLookUpEdit2View.ViewCaptionHeight = 0;
            // 
            // cOilID
            // 
            cOilID.Caption = "ID";
            cOilID.FieldName = "ID";
            cOilID.MinWidth = 17;
            cOilID.Name = "cOilID";
            cOilID.OptionsColumn.AllowEdit = false;
            cOilID.Width = 62;
            // 
            // cOilMaker
            // 
            cOilMaker.Caption = "الشركة المصنعة";
            cOilMaker.FieldName = "Maker";
            cOilMaker.MinWidth = 17;
            cOilMaker.Name = "cOilMaker";
            cOilMaker.OptionsColumn.AllowEdit = false;
            cOilMaker.Visible = true;
            cOilMaker.VisibleIndex = 0;
            cOilMaker.Width = 62;
            // 
            // cOilVelocity
            // 
            cOilVelocity.Caption = "اللزوجة";
            cOilVelocity.FieldName = "Velocity";
            cOilVelocity.MinWidth = 17;
            cOilVelocity.Name = "cOilVelocity";
            cOilVelocity.OptionsColumn.AllowEdit = false;
            cOilVelocity.Visible = true;
            cOilVelocity.VisibleIndex = 1;
            cOilVelocity.Width = 62;
            // 
            // cOilChange
            // 
            cOilChange.Caption = "مسافة الاستبدال";
            cOilChange.FieldName = "Change";
            cOilChange.MinWidth = 17;
            cOilChange.Name = "cOilChange";
            cOilChange.OptionsColumn.AllowEdit = false;
            cOilChange.Visible = true;
            cOilChange.VisibleIndex = 2;
            cOilChange.Width = 62;
            // 
            // cOilBarCode
            // 
            cOilBarCode.Caption = "باركود";
            cOilBarCode.FieldName = "BarCode";
            cOilBarCode.MinWidth = 17;
            cOilBarCode.Name = "cOilBarCode";
            cOilBarCode.Visible = true;
            cOilBarCode.VisibleIndex = 3;
            cOilBarCode.Width = 62;
            // 
            // txtVINCode
            // 
            txtVINCode.Location = new Point(62, 151);
            txtVINCode.Margin = new Padding(3, 2, 3, 2);
            txtVINCode.Name = "txtVINCode";
            txtVINCode.Properties.CharacterCasing = CharacterCasing.Upper;
            txtVINCode.Properties.MaxLength = 17;
            txtVINCode.Size = new Size(378, 62);
            txtVINCode.StyleController = layoutControl2;
            txtVINCode.TabIndex = 2;
            // 
            // slkpCar
            // 
            slkpCar.DataSource = resources.GetObject("slkpCar.DataSource");
            slkpCar.EditValue = "";
            slkpCar.Location = new Point(62, 85);
            slkpCar.Margin = new Padding(2);
            slkpCar.Name = "slkpCar";
            slkpCar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Plus) });
            slkpCar.Properties.DataSource = resources.GetObject("slkpCar.Properties.DataSource");
            slkpCar.Properties.DisplayMember = "FullName";
            slkpCar.Properties.NullText = "";
            slkpCar.Properties.PopupView = searchLookUpEdit1View;
            slkpCar.Properties.ShowClearButton = false;
            slkpCar.Properties.ValueMember = "Object";
            slkpCar.Size = new Size(378, 62);
            slkpCar.StyleController = layoutControl2;
            slkpCar.TabIndex = 0;
            // 
            // searchLookUpEdit1View
            // 
            searchLookUpEdit1View.ColumnPanelRowHeight = 0;
            searchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cCarID, cCarMaker, cCarModel, cCarMotor });
            searchLookUpEdit1View.DetailHeight = 320;
            searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            searchLookUpEdit1View.FooterPanelHeight = 0;
            searchLookUpEdit1View.GroupRowHeight = 0;
            searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            searchLookUpEdit1View.OptionsCustomization.AllowFilter = false;
            searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            searchLookUpEdit1View.OptionsView.ShowIndicator = false;
            searchLookUpEdit1View.RowHeight = 0;
            searchLookUpEdit1View.ViewCaptionHeight = 0;
            // 
            // cCarID
            // 
            cCarID.Caption = "ID";
            cCarID.FieldName = "ID";
            cCarID.MinWidth = 17;
            cCarID.Name = "cCarID";
            cCarID.Width = 62;
            // 
            // cCarMaker
            // 
            cCarMaker.Caption = "شركة الصنع";
            cCarMaker.FieldName = "Maker";
            cCarMaker.MinWidth = 17;
            cCarMaker.Name = "cCarMaker";
            cCarMaker.OptionsColumn.AllowEdit = false;
            cCarMaker.Visible = true;
            cCarMaker.VisibleIndex = 0;
            cCarMaker.Width = 62;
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
            cCarModel.Width = 62;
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
            cCarMotor.Width = 62;
            // 
            // btnBack
            // 
            btnBack.Appearance.BackColor = Color.DarkOrange;
            btnBack.Appearance.Options.UseBackColor = true;
            btnBack.Location = new Point(192, 283);
            btnBack.Margin = new Padding(0);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(102, 62);
            btnBack.StyleController = layoutControl2;
            btnBack.TabIndex = 4;
            btnBack.Text = "رجوع";
            // 
            // layoutControlGroup1
            // 
            layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutControlGroup1.GroupBordersVisible = false;
            layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { emptySpaceItem1, layoutControlItem1, layoutControlItem2, layoutControlItem3, emptySpaceItem2, emptySpaceItem8, emptySpaceItem3, layoutControlItem4, layoutControlItem10, emptySpaceItem4 });
            layoutControlGroup1.Name = "Root";
            layoutControlGroup1.Size = new Size(538, 385);
            layoutControlGroup1.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(0, 0);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(50, 365);
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = slkpCar;
            layoutControlItem1.Location = new Point(50, 73);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(468, 66);
            layoutControlItem1.Text = "السيارة ";
            layoutControlItem1.TextSize = new Size(74, 32);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = txtVINCode;
            layoutControlItem2.Location = new Point(50, 139);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(468, 66);
            layoutControlItem2.Text = "رقم الهيكل";
            layoutControlItem2.TextSize = new Size(74, 32);
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = slkpOil;
            layoutControlItem3.Location = new Point(50, 205);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(468, 66);
            layoutControlItem3.Text = "الزيت";
            layoutControlItem3.TextSize = new Size(74, 32);
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.AllowHotTrack = false;
            emptySpaceItem2.Location = new Point(50, 337);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(468, 28);
            emptySpaceItem2.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem8
            // 
            emptySpaceItem8.AllowHotTrack = false;
            emptySpaceItem8.Location = new Point(50, 0);
            emptySpaceItem8.MaxSize = new Size(0, 73);
            emptySpaceItem8.MinSize = new Size(10, 73);
            emptySpaceItem8.Name = "emptySpaceItem9";
            emptySpaceItem8.Size = new Size(468, 73);
            emptySpaceItem8.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem8.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem3
            // 
            emptySpaceItem3.AllowHotTrack = false;
            emptySpaceItem3.Location = new Point(286, 271);
            emptySpaceItem3.MinSize = new Size(104, 24);
            emptySpaceItem3.Name = "emptySpaceItem3";
            emptySpaceItem3.Size = new Size(232, 66);
            emptySpaceItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem3.TextSize = new Size(0, 0);
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = btnSave;
            layoutControlItem4.Location = new Point(50, 271);
            layoutControlItem4.MaxSize = new Size(120, 66);
            layoutControlItem4.MinSize = new Size(120, 66);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new Size(120, 66);
            layoutControlItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem4.TextSize = new Size(0, 0);
            layoutControlItem4.TextVisible = false;
            // 
            // layoutControlItem10
            // 
            layoutControlItem10.Control = btnBack;
            layoutControlItem10.Location = new Point(180, 271);
            layoutControlItem10.MaxSize = new Size(106, 66);
            layoutControlItem10.MinSize = new Size(106, 66);
            layoutControlItem10.Name = "layoutControlItem4";
            layoutControlItem10.Size = new Size(106, 66);
            layoutControlItem10.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem10.TextSize = new Size(0, 0);
            layoutControlItem10.TextVisible = false;
            // 
            // emptySpaceItem4
            // 
            emptySpaceItem4.AllowHotTrack = false;
            emptySpaceItem4.Location = new Point(170, 271);
            emptySpaceItem4.MaxSize = new Size(10, 0);
            emptySpaceItem4.MinSize = new Size(10, 10);
            emptySpaceItem4.Name = "emptySpaceItem4";
            emptySpaceItem4.Size = new Size(10, 66);
            emptySpaceItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem4.TextSize = new Size(0, 0);
            // 
            // AddCustomerCar
            // 
            AutoScaleDimensions = new SizeF(10F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl2);
            Name = "AddCustomerCar";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(538, 385);
            ((System.ComponentModel.ISupportInitialize)layoutControl2).EndInit();
            layoutControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)slkpOil.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit2View).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtVINCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)slkpCar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)searchLookUpEdit1View).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem8).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem10).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl2;
        private DevExpress.XtraEditors.SimpleButton btnBack;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem10;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem8;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private CustomControls.CustomSearchLookupEdit slkpOil;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit2View;
        private DevExpress.XtraGrid.Columns.GridColumn cOilID;
        private DevExpress.XtraGrid.Columns.GridColumn cOilMaker;
        private DevExpress.XtraGrid.Columns.GridColumn cOilVelocity;
        private DevExpress.XtraGrid.Columns.GridColumn cOilChange;
        private DevExpress.XtraGrid.Columns.GridColumn cOilBarCode;
        private DevExpress.XtraEditors.TextEdit txtVINCode;
        private CustomControls.CustomSearchLookupEdit slkpCar;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn cCarID;
        private DevExpress.XtraGrid.Columns.GridColumn cCarMaker;
        private DevExpress.XtraGrid.Columns.GridColumn cCarModel;
        private DevExpress.XtraGrid.Columns.GridColumn cCarMotor;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
    }
}
