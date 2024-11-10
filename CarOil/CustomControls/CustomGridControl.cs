using DevExpress.XtraMap.Drawing.DirectD3D9;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarOil.CustomControls
{
    public partial class CustomGridControl : DevExpress.XtraGrid.GridControl
    {
        public CustomGridControl()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }

        public override object DataSource
        {
            get { return base.DataSource; }
            set { base.DataSource = value; RefreshDataSource(); Refresh(); }
        }
    }
}
