using Business_Layer;
using Inventory.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Supplier_sProduct.Controls
{
    public partial class ctrlShowSuppliers_ProductInfo : clsBaseControl
    {
        public ctrlShowSuppliers_ProductInfo()
        {
            InitializeComponent();
        }




        public clsSupplierProducts Supplier_sProduct { get; private set; }
        public string Message { get; set; } = "Cannot Find Product";

        public void Find(uint Supplier_sProductID)
        {
            Find(() => clsSupplierProducts.Find(Supplier_sProductID));
        }

        public void Find(uint SupplierID , uint ProductID)
        {
            Find(() => clsSupplierProducts.Find(SupplierID, ProductID));
        }

        public void Find(string SKU)
        {
            Find(() => clsSupplierProducts.Find(SKU));
        }

        private void Find(Func<clsSupplierProducts> del)
        {
            Supplier_sProduct = del?.Invoke();
            
            if(Supplier_sProduct != null && Supplier_sProduct.ID.HasValue)
            {
                _LoadForm();
                Supplier_sProduct.Subscribe(UpdateStockLevel);
            }
            else
            {
                MessageBox.Show(Message , "" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadEmptyForm();
            }
        }

        public void LoadEmptyForm()
        {
            ctrlProductInfo1.LoadEmptyForm();
            ctrlShowSupplierInfo1.LoadEmptySupplier();
            lblID.Text = "??";
            lblUnitPrice.Text = "??";
            lblCreatedUser.Text = "??";
            lblInitialDate.Text = "??";
            lblLowStockThreshold.Text = "??";
            lblNumberOfProduct.Text = "??";
            lblSKU.Text = "??";
            pictureBox1.ImageLocation = null;
            lblStockLevel.Text = "??";
        }

        void _LoadForm()
        {
            ctrlProductInfo1.Find(Supplier_sProduct.Product.ProductID);
            ctrlShowSupplierInfo1.Find(Supplier_sProduct.Supplier.SupplierID);
            lblID.Text = Supplier_sProduct.ID.ToString();
            lblUnitPrice.Text = Supplier_sProduct.UnitPrice.ToString();
            lblCreatedUser.Text = Supplier_sProduct.CreatedUser.UserName;
            lblInitialDate.Text = clsFormat.Format(Supplier_sProduct.InitialDate);
            lblLowStockThreshold.Text = Supplier_sProduct.LowStockThreshold.ToString();
            lblNumberOfProduct.Text = Supplier_sProduct.NumberOfProducts.ToString();
            lblSKU.Text = Supplier_sProduct.SKU.ToString();
            pictureBox1.ImageLocation = (string.IsNullOrEmpty(Supplier_sProduct.ImagePath)) ?
                Supplier_sProduct.Product.DefaultImagePath :
                Supplier_sProduct.ImagePath;
            lblStockLevel.Text = Supplier_sProduct.StockLevel.ToString();
        }

        public void UpdateNumberOfProduct()
        {
            lblNumberOfProduct.Text = Supplier_sProduct?.NumberOfProducts.ToString() ?? "??";
        }

        public void UpdateStockLevel(object sender, clsSupplierProducts.TransactionEventArgs e)
        {
            lblStockLevel.Text=Supplier_sProduct?.StockLevel.ToString() ?? "??";
        }
    }
}
