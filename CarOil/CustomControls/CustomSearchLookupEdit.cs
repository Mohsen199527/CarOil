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
    public partial class CustomSearchLookupEdit : DevExpress.XtraEditors.SearchLookUpEdit
    {
        public CustomSearchLookupEdit()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }

        private object _datasource = new object();
        public object DataSource
        {
            get
            {
                return _datasource;
            }
            set
            {
                _datasource = value;
                this.Properties.DataSource = _datasource;
                OnPropertiesChanged();
            }
        }
        public void RefreshText()
        {
            Text = this.EditValue.GetType().GetProperty(Properties.DisplayMember.ToString())?.GetValue(this.EditValue)?.ToString() ?? "";
        }
    }
}
