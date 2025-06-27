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

namespace Inventory.Products.Controls
{
    public partial class ctrlShortProductInfo : clsBaseControl
    {
        public ctrlShortProductInfo()
        {
            InitializeComponent();


        }


        public void OnUpdateProduct(frmAddEditProduct.enMode Mode, uint ProductID)
        {
            if (Mode == frmAddEditProduct.enMode.Update)
            {
                Find(ProductID);
            }
        }

        public void Find( uint ProductID)
        {
            Find(() => { return clsProduct.Find(ProductID); });
        }

        public void Find(clsProduct Product)
        {
            Find(()=> { return Product; } );
        }

        public clsProduct Product { get; set; }

        void Find(Func<clsProduct> GetProductDelegate)
        {
            Product = GetProductDelegate?.Invoke();
            if(Product != null)
            {
                _LoadForm();
            }
            else
            {
                LoadEmptyForm();
            }
        }

        void _LoadForm()
        {
            lblProductD.Text = Product.ProductID.ToString();
            lblProductName.Text = Product.ProductName.ToString();
            lblCategory.Text = Product.Category.Name.ToString();
            ctrlMandatoryPictureBox1.ImageLocation = Product.DefaultImagePath;
            //if (!ctrlMandatoryPictureBox1.IsValidImage())
            //{
            //    MessageBox.Show("Failed to load picture", "",
            //        MessageBoxButtons.OK, MessageBoxIcon.Error);

            //}
        }
        public void LoadEmptyForm()
        {
            lblProductD.Text = "??";
            lblProductName.Text = "??";
            lblCategory.Text = "??";
            ctrlMandatoryPictureBox1.Image = ctrlMandatoryPictureBox1.DefaultImage;
        }

        private void lblProductName_MouseEnter(object sender, EventArgs e)
        {
            lblProductName.ForeColor = ColorTranslator.FromHtml("#DEDC4A");
        }

        private void lblProductName_MouseLeave(object sender, EventArgs e)
        {
            lblProductName.ForeColor = Color.Brown;
        }

        public void Edit()
        {
            btnEdit.PerformClick();
        }

        public void Delete()
        {
            btnDelete.PerformClick();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            frmAddEditProduct frm = new frmAddEditProduct(Product.ProductID);
            frm.OnUpdateOrInsertProduct += OnUpdateProduct;

            frm.ShowDialog();
        }

        public event EventHandler OnDeleteProduct;
        private void btnDelete_Click(object sender, EventArgs e)
        {
           if( MessageBox.Show("Are you sure you want to delete this product?" , Product.ProductName
               ,MessageBoxButtons.YesNo , MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if(clsProduct.DeleteProduct(Product.ProductID))
                {
                    OnDeleteProduct?.Invoke(this, EventArgs.Empty);
                    MessageBox.Show("Product Deleted Successfully", ""
                        , MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LoadEmptyForm();
                    Product = null;
                }
                else
                {
                    MessageBox.Show("Cannot Delete Product","",
                        MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }

        }

        private void lblProductName_Click(object sender, EventArgs e)
        {
            frmShowProductInfo frm = new frmShowProductInfo(Product.ProductID);
            frm.ShowDialog();
        }
    }
}
