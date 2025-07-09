using Business_Layer;
using Inventory.Products.Controls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utility;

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
            Task<HashSet<clsProduct>> GetProductsTask = clsProduct.ListProductsAsync();
            InitializeComponent();
            Task LoadCategoriesTask = LoadCategoriesComboBox();
            liProducts = await GetProductsTask;
            ListProducts(liProducts);
        }

        HashSet<clsProduct> liProducts = new HashSet<clsProduct>();

        object LockObject = new object();
         void ListProducts(IEnumerable<clsProduct> liProducts)
        {

            flowLayoutPanel1.Controls.Clear();
            HashSet<ctrlShortProductInfo> li = new HashSet<ctrlShortProductInfo>(liProducts.Count());
            Parallel.ForEach( liProducts, (product) =>
            {
                ctrlShortProductInfo ctrl = _PrepareControl(product);
                lock (LockObject)
                {
                    li.Add(ctrl);
                }
            });

            
            flowLayoutPanel1.Controls.AddRange(li.ToArray());
            
        }


        ctrlShortProductInfo _PrepareControl(clsProduct Product)
        {
            ctrlShortProductInfo ctrl = new ctrlShortProductInfo();
            ctrl.Find(Product);
            ctrl.ContextMenuStrip = contextMenuStrip1;
            ctrl.OnDeleteProduct += DeleteProduct;
            return ctrl;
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
            
            ListProducts(liProducts.Where(product => 
             {
                 return FilterByProductName(product.ProductName) &&
                 product.Category.Name == ((cbCategories.SelectedIndex != 0) ?
                 cbCategories.Text : product.Category.Name);
             }).Select(product =>product).ToHashSet());;

        }


        bool FilterByProductName(string productName)
        {
            return (productName.ToLower().StartsWith(txtProductName.Text.ToLower()) ||
                    clsMyString.Difference(productName.ToLower(), txtProductName.Text.ToLower()) >= 3);

        }

        //void AddProductToView(uint ProductID)
        //{
        //    ctrlShortProductInfo ctrl = new ctrlShortProductInfo();
        //    ctrl.Find(ProductID);
        //    ctrl.ContextMenuStrip = contextMenuStrip1;
        //    ctrl.OnDeleteProduct += DeleteProduct;
        //    flowLayoutPanel1.Controls.Add(ctrl);
        //}

        void OnAddNewProducts(frmAddEditProduct.enMode Mode, uint ProductID)
        {
            if(Mode == frmAddEditProduct.enMode.AddNew)
            {
                clsProduct Product = clsProduct.Find(ProductID);
                liProducts.Add(Product);
                bool IsMeetTheFilter = false;
                if((IsMeetTheFilter =FilterByProductName(Product.ProductName)))
                {
                    if(cbCategories.SelectedIndex != 0)
                    {
                        IsMeetTheFilter &= Product.Category.Name == cbCategories.Text;
                    }
                }
                if (IsMeetTheFilter)
                {
                    ctrlShortProductInfo ctrl = _PrepareControl(Product);
                    flowLayoutPanel1.Controls.Add(ctrl);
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
                liProducts.Remove(ctrl.Product);
                ctrl.Dispose();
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

        private void flowLayoutPanel1_ControlAdded(object sender, System.Windows.Forms.ControlEventArgs e)
        {
            lblRecords.Text = "#Records: " + flowLayoutPanel1.Controls.Count;
        }
    }
}
