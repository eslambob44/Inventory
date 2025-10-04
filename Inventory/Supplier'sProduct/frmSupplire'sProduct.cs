using Business_Layer;
using Inventory.Products;
using Inventory.Suppliers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Supplier_sProduct
{
    public partial class frmSupplire_sProduct : clsBaseForm
    {
        public frmSupplire_sProduct()
        {

            LoadAsync();
        }

        string _FilterValue = null;

        DataTable _dtProducts;

        DataTable dtProducts
        {
            get {  return _dtProducts; }
            set
            {
                _dtProducts = value;
                _LoadDGV(_dtProducts.DefaultView);
            }
        }

        void _LoadDGV(DataView dvProducts)
        {
            dgvProducts.DataSource = dvProducts;
            lblRecords.Text = "#Records: "+dvProducts.Count.ToString();
            ApplyFilter(_Filter, _FilterValue, dvProducts, cbFilter.Text);
        }

        async Task LoadCategories()
        {
            DataTable dtCategories = await clsCategory.ListAsync();
            cbCategory.Items.Clear();
            cbCategory.Items.Add("All");
            foreach(DataRow dr in dtCategories.Rows)
            {
                cbCategory.Items.Add(dr["Category"].ToString());
            }

            cbCategory.SelectedIndex = 0;

        }


        async public void LoadAsync()
        {
            Task<DataTable> TaskProducts = clsSupplierProducts.ListAsync();
            InitializeComponent();
            dtProducts = await TaskProducts;
            Task TaskCategories = LoadCategories();
            cbFilter.SelectedIndex = 0;



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        enum enFilter { [None]None , [IntFilter]ID , SKU,ProductName , SupplierName , [MultipleChoices("All")]Category};
        enFilter _Filter = enFilter.None;

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _Filter = (enFilter)cbFilter.SelectedIndex;
            cbCategory.SelectedIndex = 0;
            txtFilter.Visible = false;
            txtFilter.Clear();
            cbCategory.Visible = false;
            switch(_Filter)
            {
                case enFilter.Category:
                    cbCategory.Visible=true; break;
                case enFilter.None:
                    break;
                default:
                    if (_Filter == enFilter.ID)
                        txtFilter.ValidateType = Inventory.Controls.ctrlTextBoxValidate.enValidate.Int;
                    else
                        txtFilter.ValidateType = Inventory.Controls.ctrlTextBoxValidate.enValidate.String;
                    txtFilter.Visible=true; break;
            }
            _FilterValue = null;
            ApplyFilter(_Filter, _FilterValue, dtProducts.DefaultView);


        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            _FilterValue = txtFilter.Text;
            ApplyFilter(_Filter,_FilterValue , dtProducts.DefaultView , cbFilter.Text);
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterValue = cbCategory.Text;
            ApplyFilter(_Filter, _FilterValue, dtProducts.DefaultView, cbFilter.Text);
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            frmAddEditSupplier_sProduct frm = new frmAddEditSupplier_sProduct();
            frm.ShowDialog();
            dtProducts = clsSupplierProducts.List();
        }

        int GetID()
        {
            return Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ID"].Value);
        }

        private void editProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = GetID();
            frmAddEditSupplier_sProduct frm = new frmAddEditSupplier_sProduct((uint)ID);
            frm.ShowDialog();
            dtProducts = clsSupplierProducts.List();
        }

        private void deleteProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = GetID();
           if(MessageBox.Show("Are you sure you want to delete this product?" , "Confirm",
                MessageBoxButtons.YesNo , MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsSupplierProducts.Delete((uint)ID))
                {
                    MessageBox.Show("Product Deleted Successfully" , "",
                        MessageBoxButtons.OK , MessageBoxIcon.Information);
                    dtProducts = clsSupplierProducts.List();
                }
                else
                {
                    MessageBox.Show("Failed To Delete Product" , "",
                        MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
        }

        private void showProductInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint ProductID = Convert.ToUInt32
                (dgvProducts.SelectedRows[0].Cells["Product ID"].Value);
            frmShowProductInfo frm = new frmShowProductInfo(ProductID);
            frm.ShowDialog();
        }

        private void showSupplierInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint SupplierID = Convert.ToUInt32
                (dgvProducts.SelectedRows[0].Cells["Supplier ID"].Value);
            frmSupplierInfo frm = new frmSupplierInfo(SupplierID);
            frm.ShowDialog();
        }

        private void showSuppliers_ProductInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = GetID();
            frmSupplier_sProductInfo frm = new frmSupplier_sProductInfo((uint)ID);
            frm.ShowDialog();
        }

        private void stockTransactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = GetID();
            frmStockTransaction frm = new frmStockTransaction((uint)ID);
            frm.ShowDialog();
            dtProducts = clsSupplierProducts.List();
        }

        private void showTransactionHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = GetID();
            frmTransactionHistory frm = new frmTransactionHistory((uint)ID);
            frm.ShowDialog();
        }
    }
}
