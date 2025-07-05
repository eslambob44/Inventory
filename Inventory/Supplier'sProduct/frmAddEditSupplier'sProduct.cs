using Business_Layer;
using Inventory.Controls;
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

namespace Inventory.Supplier_sProduct
{
    public partial class frmAddEditSupplier_sProduct : clsBaseForm
    {

        enum enMode { AddNew , Update}

        enMode _Mode;
        public frmAddEditSupplier_sProduct()
        {
            InitializeComponent();
            SuppliersProducts = new clsSupplierProducts();
            _Mode = enMode.AddNew;
        }


        private string ProductImageLocation;

        clsSupplierProducts SuppliersProducts;

        public frmAddEditSupplier_sProduct(uint ID)
        {
            InitializeComponent();
           SuppliersProducts= clsSupplierProducts.Find(ID);
            
            _Mode = enMode.Update;
            txtInitialStockQuantity.Enabled = false;
            


        }

        void _LoadAddNewForm()
        {
            SuppliersProducts.CreatedUserID = clsGlobal.CurrentUser.UserID; 
        }


        void _LoadProductAndSupplier()
        {
            ctrlSupplierFilter1.Find(SuppliersProducts.SupplierID.Value);
            guna2TabControl1.SelectedIndex = 1;
            ctrlProductFilter1.Find(SuppliersProducts.ProductID.Value);

            SupplierID = ctrlSupplierFilter1.Supplier?.SupplierID;
            ProductID = ctrlProductFilter1.Product?.ProductID;

            
        }

        void _SetProductNameAndSupplierName()
        {
            lblProductName.Text = ctrlProductFilter1.Product.ProductName;
            lblSupplierName.Text = ctrlSupplierFilter1.Supplier.SupplierName;
        }


        void _LoadUpdatedForm()
        {


            

            if (SupplierID != null && ProductID != null)
            {
                lblFormName.Text = "Update Supplier's Product";
                this.Text = lblFormName.Text;
                ProductImageLocation = (string.IsNullOrEmpty(SuppliersProducts.ImagePath)) ?
                    ctrlProductFilter1.Product.DefaultImagePath : SuppliersProducts.ImagePath;
                ctrlSupplierFilter1.FilterEnabled = false;
                ctrlProductFilter1.FilterEnabled = false;
                tabPage1.Tag = 1;
                tabPage2.Tag = 1;
                guna2TabControl1.SelectedIndex = 2;
                lblID.Text = SuppliersProducts.ID.ToString();
                txtInitialStockQuantity.Text = SuppliersProducts.InitialStockQuantity.ToString();
                txtLowStockThreshold.Text = SuppliersProducts.LowStockThreshold.ToString();
                txtUnitPrice.Text = SuppliersProducts.UnitPrice.ToString();
                pictureBox1.ImageLocation = ProductImageLocation;

                llblSetImageToDefault.Visible = (pictureBox1.ImageLocation !=
                    ctrlProductFilter1.Product.DefaultImagePath);

                _SetProductNameAndSupplierName();
                btnSave.Enabled = true;

            }
            
        }


        uint? ProductID = null;
        uint? SupplierID = null;

        private void btnNext_Click(object sender, EventArgs e)
        {
            guna2TabControl1.SelectedIndex++;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            guna2TabControl1.SelectedIndex--;
        }

        private void guna2TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnPrevious.Visible = guna2TabControl1.SelectedIndex != 0;
            btnNext.Visible = guna2TabControl1.SelectedIndex != 2;
            TabPage tp = (guna2TabControl1.SelectedIndex == 0)?
                tabPage1 : tabPage2;

            btnNext.Enabled = Convert.ToInt16(tp.Tag.ToString()) == 1;
                
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void _CheckIfSupplierHaveTheSameProduct()
        {
            if(ProductID != null && SupplierID != null  )
            {
                _SetProductNameAndSupplierName();
                if (_Mode == enMode.AddNew)
                {
                    if (clsSupplierProducts.IsSupplierHasAlreadyThisProduct(SupplierID.Value
                        , ProductID.Value))
                    {
                        MessageBox.Show("This supplier have already this product");
                        if (guna2TabControl1.SelectedIndex == 1) btnNext.Enabled = false;
                        tabPage2.Tag = 0;
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        tabPage2.Tag = 1;
                        pictureBox1.ImageLocation = ctrlProductFilter1.Product.DefaultImagePath;
                        ProductImageLocation = ctrlProductFilter1.Product.DefaultImagePath;
                        btnSave.Enabled = true;
                    }
                }
            }
        }

        private void ctrlSupplierFilter1_onSupplierChanged(object sender, Suppliers.Controls.ctrlShowSupplierInfo.SupplierEventArgs e)
        {
            SupplierID = e.SupplierID;
            btnNext.Enabled = e.SupplierID != null;
            tabPage1.Tag = (e.SupplierID != null) ? 1 : 0;
            _CheckIfSupplierHaveTheSameProduct();


        }

        private void ctrlProductFilter1_onProductChanged(object sender, Products.Controls.ctrlProductInfo.onProductChangedEventArgs e)
        {
            btnNext.Enabled = e.IsProductExists;
            ProductID = ctrlProductFilter1.Product?.ProductID;
            tabPage2.Tag = (e.IsProductExists) ? 1 : 0;
            _CheckIfSupplierHaveTheSameProduct();
        }

        private void frmAddEditSupplier_sProduct_Load(object sender, EventArgs e)
        {
            if (SuppliersProducts == null)
            {
                MessageBox.Show("Cannot find Supplirs's Product");
                this.Close();
                return;
            }

            if (SuppliersProducts?.ID != null)
            {
                
                _LoadProductAndSupplier();
                _LoadUpdatedForm();
            }
            else
                _LoadAddNewForm();
        }

        private void llblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = openFileDialog1.FileName;
                llblRemove.Visible = true;
                llblSetImageToDefault.Visible = true;
            }
        }

        private void llblRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            llblRemove.Visible = false;
            pictureBox1.ImageLocation = ProductImageLocation;
            llblSetImageToDefault.Visible =
                (pictureBox1.ImageLocation != ctrlProductFilter1.Product.DefaultImagePath);
            
        }

        private void llblSetImageToDefault_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            llblSetImageToDefault.Visible = false;
            pictureBox1.ImageLocation = ctrlProductFilter1.Product.DefaultImagePath;
            llblRemove.Visible = 
                (pictureBox1.ImageLocation != ProductImageLocation);
        }

        private void txtUnitPrice_Validating(object sender, CancelEventArgs e)
        {
            ctrlTextBoxValidate txt = sender as ctrlTextBoxValidate;
            if (string.IsNullOrEmpty(txt.Text))
            {
                 e.Cancel = true;
                errorProvider1.SetError(txt, "Value cannot be empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }
        }

        private void ctrlSupplierFilter1_Validating(object sender, CancelEventArgs e)
        {
            if(ctrlSupplierFilter1.Supplier == null)
            {
                e.Cancel = true;
                errorProvider1.SetError(ctrlSupplierFilter1, "Must Choose Supplier First");
            }
            else
            {
                e.Cancel= false;
                errorProvider1.SetError(ctrlSupplierFilter1, "");
            }
        }

        private void ctrlProductFilter1_Validating(object sender, CancelEventArgs e)
        {
            if (ctrlProductFilter1.Product == null)
            {
                e.Cancel = true;
                errorProvider1.SetError(ctrlProductFilter1, "Must Choose Product First");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(ctrlProductFilter1, "");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!ValidateChildren())
            {
                MessageBox.Show("some data are missed check the red pops");
                return;
            }
            SuppliersProducts.ProductID = ctrlProductFilter1.Product.ProductID;
            SuppliersProducts.SupplierID = ctrlSupplierFilter1.Supplier.SupplierID;

            SuppliersProducts.UnitPrice = Convert.ToSingle( txtUnitPrice.Text);
            SuppliersProducts.InitialStockQuantity = Convert.ToUInt32(txtInitialStockQuantity.Text);
            SuppliersProducts.LowStockThreshold = Convert.ToInt16(txtLowStockThreshold.Text);
            SuppliersProducts.ImagePath = (pictureBox1.ImageLocation
                != ctrlProductFilter1.Product.DefaultImagePath) ? pictureBox1.ImageLocation : null;

            if(SuppliersProducts.Save())
            {
                _Mode = enMode.Update;
                _LoadUpdatedForm();
                MessageBox.Show("Product Saved Successfully");
            }
            else 
            {
                MessageBox.Show("Failed to save product");
            }
        }
    }
}
