using Business_Layer;
using DVLD_BusinessLayer;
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

namespace Inventory.Suppliers
{
    public partial class frmAddEditSupplier : Inventory.clsBaseForm
    {

        enum enMode { AddNew , Update}
        enMode _Mode;
        uint? SupplierID = null;
        clsSupplier Supplier;

        public frmAddEditSupplier()
        {
            InitializeComponent();
            
        }
        public frmAddEditSupplier(uint SupplierID)
        {
            InitializeComponent();
            this.SupplierID = SupplierID;
            

        }

        void _LoadForm()
        {
            if(SupplierID !=null)
            {
                Supplier = clsSupplier.Find(SupplierID.Value);
                if(Supplier ==null)
                {
                    MessageBox.Show("Supplier cannot be found" , "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
                else
                {
                    _Mode = enMode.Update;
                    _LoadUpdatedForm();
                }
            }

            else
            {
                Supplier = new clsSupplier();
                _Mode = enMode.AddNew;
                Supplier.CreatedUserID = clsGlobal.CurrentUser.UserID.Value;
            }
        }

        void _LoadUpdatedForm()
        {
            _LoadUpdatedFormTitle();
            lblSupplierID.Text = Supplier.SupplierID.ToString();
            txtEmail.Text = Supplier.Email;
            txtSupplierName.Text = Supplier.SupplierName;
        }

        void _LoadUpdatedFormTitle()
        {
            this.Text = "Update Supplier";
            lblFormName.Text = "Update Supplier";
        }

        private void txtSupplierName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSupplierName.Text))
            {
                errorProvider1.SetError(txtSupplierName, "This field cannot be empty");
                e.Cancel = true;
            }
            else if (_IsRepeatedSupplierName(txtSupplierName.Text))
            {
                errorProvider1.SetError(txtSupplierName, "Supplier name already used , enter another one");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtSupplierName, "");
                e.Cancel = false;
            }
        }

        bool _IsRepeatedSupplierName(string SupplierName)
        {
            switch(_Mode)
            {
                case enMode.Update:
                    return (SupplierName != Supplier.SupplierName && clsSupplier.IsSupplierExists(SupplierName));
                    
                case enMode.AddNew:
                    return (clsSupplier.IsSupplierExists(SupplierName));
                    
                default: return false;
            }
        }

        bool _IsUsedEmail(string Email)
        {
            switch (_Mode)
            {
                case enMode.Update:
                    return (Email != Supplier.Email && clsSupplier.IsUsedEmail(Email));

                case enMode.AddNew:
                    return (clsSupplier.IsUsedEmail(Email));

                default: return false;
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if(!string.IsNullOrEmpty(txtEmail.Text) && !Utility.clsValidate.IsValidEmail(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Invalid Email");
                e.Cancel= true;
            }
            else if(_IsUsedEmail(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Email already exists , Use another email");
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
                e.Cancel = false;
            }
        }

        public Action<uint> onSupplierChange;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Fields are invalid , Check red pobs","Invalid input",
                    MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            Supplier.SupplierName = txtSupplierName.Text;
            Supplier.Email = txtEmail.Text;
            

            if(Supplier.Save())
            {
                string State = (_Mode == enMode.AddNew) ? "Added" : "Updated";
                MessageBox.Show($"Supplier {State} Successfully");
                _LoadUpdatedFormTitle();
                lblSupplierID.Text = Supplier.SupplierID.ToString();
                _Mode = enMode.Update;
                onSupplierChange?.Invoke(Supplier.SupplierID);
                
            }
            else
            {
                string State = (_Mode == enMode.AddNew) ? "Add" : "Update";
                MessageBox.Show($"Failed to {State} Supplier" , "Process failed" , 
                    MessageBoxButtons.OK, MessageBoxIcon.Error );
                return;
            }
        }

        private void frmAddEditSupplier_Load(object sender, EventArgs e)
        {
            _LoadForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
