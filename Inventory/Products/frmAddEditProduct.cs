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

namespace Inventory.Products
{
    public partial class frmAddEditProduct : Inventory.clsBaseForm
    {
        public frmAddEditProduct()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            _LoadForm();
        }

        public frmAddEditProduct(uint ProductID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _LoadForm(ProductID);
        }

        clsProduct _Product;

        async Task _LoadCategories()
        {
            cbCategory.Items.Clear();
            Task<DataTable> Task =  clsCategory.ListAsync();
            DataTable dtCategories = await Task;
            foreach(DataRow row in dtCategories.Rows)
            {
                cbCategory.Items.Add(row["Category"].ToString());
            }
            cbCategory.SelectedIndex = 0;
        }

        async void _LoadForm(uint? ProductID = null)
        {
            Task task = _LoadCategories();
            if(_Mode == enMode.AddNew)
            {
                _Product = new clsProduct();
                _Product.CreatedUserID = clsGlobal.CurrentUser.UserID.Value;
            }
            else
            {
                _Product = clsProduct.Find(ProductID.Value);
                if(_Product == null)
                {
                    MessageBox.Show("Product Not Found" , "" 
                        , MessageBoxButtons.OK,MessageBoxIcon.Error);
                    this.Close();
                }
                else
                {
                    await task;
                    _LoadUpdatedForm();
                }
            }
        }
        public enum enMode { AddNew , Update}

        enMode _Mode;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void _LoadUpdatedFormTitle()
        {
            lblFormName.Text = "Update Product";

            this.Text = lblFormName.Text;
        }

        void _LoadUpdatedForm()
        {
            _LoadUpdatedFormTitle();
            cbCategory.SelectedIndex = cbCategory.FindString(_Product.Category.Name);
            txtProductName.Text = _Product.ProductName;
            txtUPC.Text = _Product.UPC;
            lblProductID.Text = _Product.ProductID.ToString();
            ctrlMandatoryPictureBox1.ImageLocation = _Product.DefaultImagePath;
        }

        private void ctrlMandatoryPictureBox1_onImageChanged(object sender, EventArgs e)
        {
            lblRemoveImage.Visible = ctrlMandatoryPictureBox1.IsValidImage();
            
                
            
        }

        private void txtProductName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "This Field Cant Be Empty");
                e.Cancel = true;
            }
            else if(_CheckForUsedName(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "This name is used , Choose another name");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtProductName, "");
                e.Cancel = false;
            }
        }

        private void txtUPC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUPC_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUPC.Text))
            {
                errorProvider1.SetError(txtProductName, "This Field Cant Be Empty");
                e.Cancel = true;
            }
            else if (_CheckForUsedUPC(txtUPC.Text))
            {
                errorProvider1.SetError(txtUPC, "The UPC is used , Choose another UPC");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtUPC, "");
                e.Cancel = false;
            }
        }


        bool _CheckForUsedUPC(string UPC)
        {
            if(_Mode == enMode.Update)
            {
                return (_Product.UPC != UPC
                    && clsProduct.IsUPC_Used(txtUPC.Text));
            }
            else
            {
                return clsProduct.IsUPC_Used(txtUPC.Text);
            }
        }

        bool _CheckForUsedName(string ProductName)
        {
            if(_Mode == enMode.Update)
            {
                return (_Product.ProductName.ToLower() != ProductName.ToLower()
                    && clsProduct.IsProductNameUsed(txtProductName.Text));
            }
            else
            {
                return clsProduct.IsProductNameUsed(txtProductName.Text);
            }
        }

        private void ctrlMandatoryPictureBox1_Validating(object sender, CancelEventArgs e)
        {
            if(!ctrlMandatoryPictureBox1.IsValidImage())
            {
                errorProvider1.SetError(ctrlMandatoryPictureBox1, "You have to choose an image first");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(ctrlMandatoryPictureBox1, "");
                e.Cancel = false;
            }
        }

        private void lblRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ctrlMandatoryPictureBox1.ImageLocation = "";
        }

        private void lblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ctrlMandatoryPictureBox1.ImageLocation=openFileDialog1.FileName;
            }
        }

        public Action<enMode ,uint> OnUpdateOrInsertProduct ;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are invalid , Check the red pops to see the errors",
                    "Invalid Fields", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Product.UPC = txtUPC.Text;
            _Product.CategoryID = clsCategory.Find(cbCategory.Text).CategoryID;
            _Product.ProductName = txtProductName.Text;
            _Product.DefaultImagePath = ctrlMandatoryPictureBox1.ImageLocation;

            if (_Product.Save())
            {
                string State = (_Mode == enMode.AddNew)? "Added" : "Updated";
                
                OnUpdateOrInsertProduct?.Invoke(_Mode , _Product.ProductID);
                _Mode = enMode.Update;
                _LoadUpdatedFormTitle();
                MessageBox.Show("Product "+State+" Successfully","",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
               
            }
            else
            {
                string State = (_Mode == enMode.AddNew) ? "Add" : "Update";
                MessageBox.Show("Failed To "+State +" Product" , "" 
                    ,MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
