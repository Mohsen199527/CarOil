namespace CarOil.Dialogs
{
    partial class CarDetailsPreview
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
            layoutControl2 = new DevExpress.XtraLayout.LayoutControl();
            btnAddCar = new DevExpress.XtraEditors.SimpleButton();
            gridControl1 = new CustomControls.CustomGridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            cNo = new DevExpress.XtraGrid.Columns.GridColumn();
            cID = new DevExpress.XtraGrid.Columns.GridColumn();
            cMaker = new DevExpress.XtraGrid.Columns.GridColumn();
            cVIN = new DevExpress.XtraGrid.Columns.GridColumn();
            cRecommendedViscocity = new DevExpress.XtraGrid.Columns.GridColumn();
            cOil = new DevExpress.XtraGrid.Columns.GridColumn();
            cDelete = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemButtonEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            btnBack = new DevExpress.XtraEditors.SimpleButton();
            layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem10 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem6 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem7 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem8 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl2).BeginInit();
            layoutControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEdit1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            SuspendLayout();
            // 
            // layoutControl2
            // 
            layoutControl2.Controls.Add(btnAddCar);
            layoutControl2.Controls.Add(gridControl1);
            layoutControl2.Controls.Add(btnBack);
            layoutControl2.Dock = DockStyle.Fill;
            layoutControl2.Location = new Point(0, 0);
            layoutControl2.Margin = new Padding(0);
            layoutControl2.Name = "layoutControl2";
            layoutControl2.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl2.Root = layoutControlGroup1;
            layoutControl2.Size = new Size(632, 608);
            layoutControl2.TabIndex = 2;
            layoutControl2.Text = "layoutControl2";
            // 
            // btnAddCar
            // 
            btnAddCar.Appearance.BackColor = Color.DarkOrange;
            btnAddCar.Appearance.Options.UseBackColor = true;
            btnAddCar.Location = new Point(457, 472);
            btnAddCar.Margin = new Padding(0);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.Size = new Size(163, 62);
            btnAddCar.StyleController = layoutControl2;
            btnAddCar.TabIndex = 3;
            btnAddCar.Text = "اضافة سيارة +";
            // 
            // gridControl1
            // 
            gridControl1.EmbeddedNavigator.Margin = new Padding(2, 0, 2, 0);
            gridControl1.Location = new Point(62, 85);
            gridControl1.MainView = gridView1;
            gridControl1.Margin = new Padding(3, 2, 3, 2);
            gridControl1.Name = "gridControl1";
            gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemButtonEdit1 });
            gridControl1.Size = new Size(558, 383);
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.ColumnPanelRowHeight = 0;
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cNo, cID, cMaker, cVIN, cRecommendedViscocity, cOil, cDelete });
            gridView1.DetailHeight = 320;
            gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            gridView1.FooterPanelHeight = 0;
            gridView1.GridControl = gridControl1;
            gridView1.GroupRowHeight = 0;
            gridView1.LevelIndent = 0;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsBehavior.ReadOnly = true;
            gridView1.OptionsView.AnimationType = DevExpress.XtraGrid.Views.Base.GridAnimationType.AnimateAllContent;
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ShowIndicator = false;
            gridView1.PreviewIndent = 0;
            gridView1.RowHeight = 0;
            gridView1.ViewCaptionHeight = 0;
            // 
            // cNo
            // 
            cNo.Name = "cNo";
            cNo.Tag = "cNo";
            cNo.UnboundDataType = typeof(int);
            cNo.Visible = true;
            cNo.VisibleIndex = 0;
            cNo.Width = 83;
            // 
            // cID
            // 
            cID.Caption = "ID";
            cID.FieldName = "ID";
            cID.MinWidth = 17;
            cID.Name = "cID";
            cID.Width = 62;
            // 
            // cMaker
            // 
            cMaker.Caption = "السيارة";
            cMaker.FieldName = "Car.FullName";
            cMaker.MinWidth = 17;
            cMaker.Name = "cMaker";
            cMaker.Visible = true;
            cMaker.VisibleIndex = 1;
            cMaker.Width = 523;
            // 
            // cVIN
            // 
            cVIN.Caption = "رقم الهيكل";
            cVIN.FieldName = "VIN";
            cVIN.Name = "cVIN";
            cVIN.Visible = true;
            cVIN.VisibleIndex = 2;
            cVIN.Width = 277;
            // 
            // cRecommendedViscocity
            // 
            cRecommendedViscocity.Caption = "اللزوجة الموصى بها";
            cRecommendedViscocity.FieldName = "Car.RecommendedViscocity";
            cRecommendedViscocity.Name = "cRecommendedViscocity";
            cRecommendedViscocity.Visible = true;
            cRecommendedViscocity.VisibleIndex = 3;
            cRecommendedViscocity.Width = 327;
            // 
            // cOil
            // 
            cOil.Caption = "الزيت";
            cOil.FieldName = "Oil.FullName";
            cOil.Name = "cOil";
            cOil.Visible = true;
            cOil.VisibleIndex = 4;
            cOil.Width = 330;
            // 
            // cDelete
            // 
            cDelete.ColumnEdit = repositoryItemButtonEdit1;
            cDelete.Name = "cDelete";
            cDelete.Visible = true;
            cDelete.VisibleIndex = 5;
            // 
            // repositoryItemButtonEdit1
            // 
            repositoryItemButtonEdit1.AutoHeight = false;
            repositoryItemButtonEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
            repositoryItemButtonEdit1.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            repositoryItemButtonEdit1.Name = "repositoryItemButtonEdit1";
            repositoryItemButtonEdit1.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // btnBack
            // 
            btnBack.Appearance.BackColor = Color.DarkOrange;
            btnBack.Appearance.Options.UseBackColor = true;
            btnBack.Location = new Point(62, 472);
            btnBack.Margin = new Padding(0);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(102, 62);
            btnBack.StyleController = layoutControl2;
            btnBack.TabIndex = 2;
            btnBack.Text = "رجوع";
            // 
            // layoutControlGroup1
            // 
            layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutControlGroup1.GroupBordersVisible = false;
            layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem10, emptySpaceItem6, emptySpaceItem7, emptySpaceItem8, layoutControlItem1, emptySpaceItem1, layoutControlItem2 });
            layoutControlGroup1.Name = "Root";
            layoutControlGroup1.Size = new Size(632, 608);
            layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem10
            // 
            layoutControlItem10.Control = btnBack;
            layoutControlItem10.Location = new Point(50, 460);
            layoutControlItem10.MaxSize = new Size(106, 66);
            layoutControlItem10.MinSize = new Size(106, 66);
            layoutControlItem10.Name = "layoutControlItem4";
            layoutControlItem10.Size = new Size(106, 66);
            layoutControlItem10.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem10.TextSize = new Size(0, 0);
            layoutControlItem10.TextVisible = false;
            // 
            // emptySpaceItem6
            // 
            emptySpaceItem6.AllowHotTrack = false;
            emptySpaceItem6.Location = new Point(50, 0);
            emptySpaceItem6.MaxSize = new Size(0, 73);
            emptySpaceItem6.MinSize = new Size(22, 73);
            emptySpaceItem6.Name = "emptySpaceItem1";
            emptySpaceItem6.Size = new Size(562, 73);
            emptySpaceItem6.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem6.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem7
            // 
            emptySpaceItem7.AllowHotTrack = false;
            emptySpaceItem7.Location = new Point(156, 460);
            emptySpaceItem7.MinSize = new Size(104, 24);
            emptySpaceItem7.Name = "emptySpaceItem3";
            emptySpaceItem7.Size = new Size(289, 66);
            emptySpaceItem7.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem7.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem8
            // 
            emptySpaceItem8.AllowHotTrack = false;
            emptySpaceItem8.Location = new Point(50, 526);
            emptySpaceItem8.Name = "emptySpaceItem9";
            emptySpaceItem8.Size = new Size(562, 62);
            emptySpaceItem8.TextSize = new Size(0, 0);
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gridControl1;
            layoutControlItem1.Location = new Point(50, 73);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(562, 387);
            layoutControlItem1.TextSize = new Size(0, 0);
            layoutControlItem1.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(0, 0);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(50, 588);
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnAddCar;
            layoutControlItem2.Location = new Point(445, 460);
            layoutControlItem2.MaxSize = new Size(167, 66);
            layoutControlItem2.MinSize = new Size(167, 66);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(167, 66);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.TextSize = new Size(0, 0);
            layoutControlItem2.TextVisible = false;
            // 
            // CarDetailsPreview
            // 
            AutoScaleDimensions = new SizeF(10F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl2);
            Margin = new Padding(3, 2, 3, 2);
            Name = "CarDetailsPreview";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(632, 608);
            ((System.ComponentModel.ISupportInitialize)layoutControl2).EndInit();
            layoutControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEdit1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem10).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem6).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem7).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem8).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl2;
        private DevExpress.XtraEditors.SimpleButton btnBack;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem10;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem6;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem7;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem8;
        private CustomControls.CustomGridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn cNo;
        private DevExpress.XtraGrid.Columns.GridColumn cID;
        private DevExpress.XtraGrid.Columns.GridColumn cMaker;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn cVIN;
        private DevExpress.XtraGrid.Columns.GridColumn cRecommendedViscocity;
        private DevExpress.XtraGrid.Columns.GridColumn cOil;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraEditors.SimpleButton btnAddCar;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraGrid.Columns.GridColumn cDelete;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEdit1;
    }
}
