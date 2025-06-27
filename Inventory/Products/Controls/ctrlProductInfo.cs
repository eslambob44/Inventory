using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Products.Controls
{
    public partial class ctrlProductInfo : clsBaseControl
    {
        public ctrlProductInfo()
        {
            InitializeComponent();
        }

        public clsProduct _Product = null;
        public string ErrorMessage { get; set; } = "Cannot Find Product"; 



        public void Find(uint ProductID)
        {
            Find(() => { return clsProduct.Find(ProductID); });
        }

        public void Find(string ProductName)
        {
            Find(() => { return clsProduct.Find(ProductName); });
        }

        public void FindByUPC(string UPC)
        {
            Find(() => { return clsProduct.FindByUPC(UPC); });
        }

        public class onProductChangedEventArgs
        {
            public bool IsProductExists { get; set; }
            public onProductChangedEventArgs(bool isProductExists)
            {
                IsProductExists = isProductExists;
            }
        }
    
        public event EventHandler<onProductChangedEventArgs> onProductChanged;
         void Find(Func<clsProduct> delFindProduct)
        {
            _Product = delFindProduct?.Invoke();

            if (_Product != null)
            {
                _LoadForm();
                onProductChanged?.Invoke(this , new onProductChangedEventArgs(true));
            }
            else
            {
                if(!string.IsNullOrEmpty(ErrorMessage)) 
                {
                    MessageBox.Show(ErrorMessage, ""
                        , MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadEmptyForm();
                    onProductChanged?.Invoke(this, new onProductChangedEventArgs(false));

                }
            }
        }


        public void LoadEmptyForm()
        {
            lblProductD.Text = "??";
            lblCategory.Text = "??";
            lblProductName.Text = "??";
            lblUPC.Text = "??";
            ctrlMandatoryPictureBox1.ImageLocation = "";
        }

        void _LoadForm()
        {
            lblProductD.Text = _Product.ProductID.ToString();
            lblCategory.Text = _Product.Category.Name;
            lblProductName.Text = _Product.ProductName.ToString();
            lblUPC.Text = _Product.UPC.ToString();
            ctrlMandatoryPictureBox1.ImageLocation = _Product.DefaultImagePath;
        }
    }
}
