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
            Task<List<clsProduct>> GetProductsTask = clsProduct.ListProductsAsync();
            InitializeComponent();
            Task LoadCategoriesTask = LoadCategoriesComboBox();
            liProducts = await GetProductsTask;
            ListProducts(liProducts);
        }

        List<clsProduct> liProducts = new List<clsProduct>();

        object LockObject = new object();
         void ListProducts(List<clsProduct> liProducts)
        {
            flowLayoutPanel1.Controls.Clear();
            List<ctrlShortProductInfo> li = new List<ctrlShortProductInfo>();
            Parallel.For(0, liProducts.Count, (i) =>
            {
                ctrlShortProductInfo ctrl = new ctrlShortProductInfo();
                ctrl.Find(liProducts[i]);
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
            DataTable dt = new DataTable();
            Task<DataTable> GetCategoriesTask = clsCategory.ListAsync();
            cbCategories.Items.Clear();
            cbCategories.Items.Add("All");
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
                liProducts = clsProduct.FilterProducts(txtProductName.Text, CategoryID: null);
            }
            else
            {
                liProducts = clsProduct.FilterProducts(txtProductName.Text, cbCategories.Text);
            }

            ListProducts(liProducts);
        }

        void AddProductToView(uint ProductID)
        {
            ctrlShortProductInfo ctrl = new ctrlShortProductInfo();
            ctrl.Find(ProductID);
            ctrl.ContextMenuStrip = contextMenuStrip1;
            ctrl.OnDeleteProduct += DeleteProduct;
            flowLayoutPanel1.Controls.Add(ctrl);
        }

        void OnAddNewProducts(frmAddEditProduct.enMode Mode, uint ProductID)
        {
            if(Mode == frmAddEditProduct.enMode.AddNew)
            {
                ushort? CategoryID = null;
                if(cbCategories.SelectedIndex != 0) 
                    CategoryID = clsCategory.Find(cbCategories.Text).CategoryID;
                if(clsProduct.IsValidProductFilter(ProductID,txtProductName.Text , (short?)CategoryID))
                {
                    AddProductToView(ProductID);
                }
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
                ctrl.Dispose();
                lblRecords.Text = "#Records: " + flowLayoutPanel1.Controls.Count;
            }
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctrlShortProductInfo ctrl = contextMenuStrip1.SourceControl as ctrlShortProductInfo;
            ctrl.Edit();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctrlShortProductInfo ctrl = contextMenuStrip1.SourceControl as ctrlShortProductInfo;
            ctrl.Delete();
        }
    }
}
