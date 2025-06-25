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


        public void Find(uint ProductID)
        {
            Find(() => { return clsProduct.Find(ProductID); });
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            frmAddEditProduct frm = new frmAddEditProduct(Product.ProductID);
            frm.OnUpdateOrInsertProduct += Find;

            frm.ShowDialog();
        }
    }
}
