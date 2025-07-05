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
    public partial class ctrlProductFilter : clsBaseControl
    {
        public ctrlProductFilter()
        {
            InitializeComponent();
        }

       

        enum enFilter { ProductID , ProductName , UPC}
        enFilter _Filter;
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Clear();
            _Filter = (enFilter)cbFilter.SelectedIndex;
            txtFilter.ValidateType = (_Filter != enFilter.ProductName) ?
                Inventory.Controls.ctrlTextBoxValidate.enValidate.Int :
                Inventory.Controls.ctrlTextBoxValidate.enValidate.String;
        }

        public void Find(uint ProductID)
        {
            cbFilter.SelectedIndex=(int)enFilter.ProductID;
            txtFilter.Text = ProductID.ToString();
            btnFind.PerformClick();
        }


        public bool FilterEnabled
        {
            get
            {
                return panel1.Enabled;

            }
            set
            {
                panel1.Enabled = value;
            }
        }

        public clsProduct Product
        {
            get
            {
                return ctrlProductInfo1.Product;
            }
        }

        public string ErrorMessage
        {
            get
            {
                return ctrlProductInfo1.ErrorMessage;
            }
            set
            {
                ctrlProductInfo1.ErrorMessage = value;
            }
        }

        public event EventHandler<ctrlProductInfo.onProductChangedEventArgs> onProductChanged;


        private void btnFind_Click(object sender, EventArgs e)
        {
            switch(_Filter)
            {
                case enFilter.UPC:
                    ctrlProductInfo1.FindByUPC(txtFilter.Text); break;
                case enFilter.ProductID:
                    ctrlProductInfo1.Find(Convert.ToUInt32(txtFilter.Text));
                    break;
                case enFilter.ProductName:
                    ctrlProductInfo1.Find(ProductName); break;
            }
        }

        private void onAddProduct(frmAddEditProduct.enMode Mode , uint ProductID)
        {
            cbFilter.SelectedIndex = (int)enFilter.ProductID;
            txtFilter.Text = ProductID.ToString();
            btnFind.PerformClick();
        }

        private void ctrlProductInfo1_onProductChanged(object sender, ctrlProductInfo.onProductChangedEventArgs e)
        {
            onProductChanged?.Invoke(this, e);
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            frmAddEditProduct frm = new frmAddEditProduct();
            frm.OnUpdateOrInsertProduct += onAddProduct;
            frm.ShowDialog();
        }

        private void ctrlProductFilter_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex =(int) enFilter.UPC;
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
                btnFind.PerformClick();
        }
    }
}
