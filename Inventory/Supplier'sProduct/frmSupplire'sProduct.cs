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

namespace Inventory.Supplier_sProduct
{
    public partial class frmSupplire_sProduct : clsBaseForm
    {
        public frmSupplire_sProduct()
        {

            LoadAsync();
        }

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
            
            Task TaskCategories = LoadCategories();
            dtProducts = await TaskProducts;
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

            ApplyFilter(_Filter, "", dtProducts.DefaultView);


        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(_Filter,txtFilter.Text , dtProducts.DefaultView , cbFilter.Text);
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter(_Filter, cbCategory.Text, dtProducts.DefaultView, cbFilter.Text);
        }
    }
}
