using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Suppliers
{
    public partial class frmManageSuppliers : clsBaseForm
    {
        public frmManageSuppliers()
        {
            _LoadFormAsync();
        }

        DataTable _dtSuppliers;
        DataTable dtSuppliers
        {
            get
            {
                return _dtSuppliers;
            }
            set
            {
                _dtSuppliers = value;
                _LoadDGV();
            }
        }

        void _LoadDGV()
        {
            dgvSuppliers.DataSource = _dtSuppliers.DefaultView;
            lblRecords.Text  = "#Records: "+dgvSuppliers.Rows.Count.ToString();
            base.ApplyFilter(_Filter,FilterValue , _dtSuppliers.DefaultView , cbFilter.Text);
        }

        async void _LoadFormAsync()
        {
            Task<DataTable> task = clsSupplier.ListAsync();
            InitializeComponent();
            dtSuppliers = await task;
            cbFilter.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        enum enFilter {[None]None, [IntFilter] SupplierID , SupplierName}
        enFilter _Filter = enFilter.None;
        string FilterValue = "";

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _Filter = (enFilter)cbFilter.SelectedIndex;
            txtFilter.Clear();
            txtFilter.Visible = _Filter != enFilter.None;
            FilterValue = "";
            base.ApplyFilter(_Filter, FilterValue, _dtSuppliers.DefaultView);
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            FilterValue = txtFilter.Text;
            base.ApplyFilter(_Filter, FilterValue, _dtSuppliers.DefaultView , cbFilter.Text);
        }

       

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(_Filter == enFilter.SupplierID)
            {
                if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        uint GetSelectedSupplierID()
        {
            return Convert.ToUInt32(dgvSuppliers.SelectedRows[0].Cells["Supplier ID"].Value.ToString());
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint SupplierID = GetSelectedSupplierID();
            frmSupplierInfo frm = new frmSupplierInfo(SupplierID);
            frm.ShowDialog();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditSupplier frm = new frmAddEditSupplier();  
            frm.ShowDialog();
            dtSuppliers = clsSupplier.List();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint supplierID = GetSelectedSupplierID();
            frmAddEditSupplier frm = new frmAddEditSupplier(supplierID);
            frm.ShowDialog();
            dtSuppliers = clsSupplier.List();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete this supplier?","Confirm",
                MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if(clsSupplier.Delete(GetSelectedSupplierID()))
                {
                    dtSuppliers = clsSupplier.List();
                    MessageBox.Show("Supplier Deleted Successfully");

                }
                else
                {
                    MessageBox.Show("Cannot delete supplier , Linked to other products", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
