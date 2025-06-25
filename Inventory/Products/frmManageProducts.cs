using Business_Layer;
using Inventory.Products.Controls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Inventory.Products
{
    public partial class frmManageProducts : Inventory.clsBaseForm
    {
        public frmManageProducts()
        {
            LoadForm();
        }

        async void LoadForm()
        {
            Task<DataTable> GetProductsTask = clsProduct.ListProductsIDAsync();
            InitializeComponent();
            dt = await GetProductsTask;
            Task LoadCategoriesTask = LoadCategoriesComboBox();


            ListProducts(dt);
        }

        DataTable dt = new DataTable();

        object LockObject = new object();
         void ListProducts(DataTable dtProducts)
        {
            flowLayoutPanel1.Controls.Clear();
            List<ctrlShortProductInfo> li = new List<ctrlShortProductInfo>();
            Parallel.For(0, dtProducts.Rows.Count, (i) =>
            {
                ctrlShortProductInfo ctrl = new ctrlShortProductInfo();
                ctrl.Find((Convert.ToUInt32(dtProducts.Rows[i]["ID"].ToString())));
                ctrl.ContextMenuStrip = contextMenuStrip1;
                ctrl.OnDeleteProduct += DeleteProduct;
                lock (LockObject)
                {
                    li.Add(ctrl);
                }
            });
            flowLayoutPanel1.Controls.AddRange(li.ToArray());
            lblRecords.Text = "#Records: " + flowLayoutPanel1.Controls.Count;
        }

        async Task LoadCategoriesComboBox()
        {
            cbCategories.Items.Clear();
            cbCategories.Items.Add("All");
            DataTable dt = new DataTable();
            Task<DataTable> GetCategoriesTask = clsCategory.ListAsync();
            dt = await GetCategoriesTask;
            foreach(DataRow dr in dt.Rows)
            {
                cbCategories.Items.Add(dr["Category"].ToString());
            }
            cbCategories.SelectedIndex = 0;
        }


        void FilterProducts()
        {
            if(cbCategories.SelectedIndex == 0)
            {
                dt = clsProduct.ListProductsID(txtProductName.Text, CategoryID: null);
            }
            else
            {
                dt = clsProduct.ListProductsID(txtProductName.Text, cbCategories.Text);
            }

            ListProducts(dt);
        }

        void OnAddNewProducts(frmAddEditProduct.enMode Mode, uint ProductID)
        {
            if(Mode == frmAddEditProduct.enMode.AddNew)
            {
                FilterProducts();
            }
        }

        private void frmManageProducts_Load(object sender, EventArgs e)
        {
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            FilterProducts();
        }

        private void cbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtProductName.Clear();
        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            frmAddEditProduct frm = new frmAddEditProduct();
            frm.OnUpdateOrInsertProduct += OnAddNewProducts;
            frm.ShowDialog();
        }

        private void DeleteProduct(object sender, EventArgs e)
        {
            ctrlShortProductInfo ctrl = sender as ctrlShortProductInfo;
            if (flowLayoutPanel1.Controls.Contains(ctrl))
            {
                flowLayoutPanel1.Controls.Remove(ctrl);
                lblRecords.Text = "#Records: " + flowLayoutPanel1.Controls.Count;
            }
        }
    }
}
