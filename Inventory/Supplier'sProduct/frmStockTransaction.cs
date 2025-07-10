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

namespace Inventory.Supplier_sProduct
{
    public partial class frmStockTransaction : clsBaseForm
    {

        public enum enTransactionType { In,Out }
        enTransactionType _TransactionType;
        uint _Supplier_sProductID;
        public frmStockTransaction(uint Supplier_sProductID, enTransactionType transaction)
        {
            InitializeComponent();
            _TransactionType = transaction;
            _Supplier_sProductID = Supplier_sProductID;
            if(transaction==enTransactionType.In)
                rbIn.Checked = true;
            else 
                rbOut.Checked = true;
        }

        public frmStockTransaction(uint Supplier_sProductID)
        {
            InitializeComponent();
            _Supplier_sProductID = Supplier_sProductID;
        }


        private void frmStockTransaction_Load(object sender, EventArgs e)
        {
            ctrlShowSuppliers_ProductInfo1.Find(_Supplier_sProductID);
            if(ctrlShowSuppliers_ProductInfo1.Supplier_sProduct == null)
            {
                MessageBox.Show("Cannot Find Product!"  , "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void txtQuantity_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtQuantity.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtQuantity, "This Field Cannot Be Empty");

            }
            else if(Convert.ToInt32(txtQuantity.Text) >
                ctrlShowSuppliers_ProductInfo1.Supplier_sProduct.NumberOfProducts
                && _TransactionType == enTransactionType.Out)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtQuantity, "Cannot take from inventory more than it have");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtQuantity, "");
            }
        }

        private void rbIn_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if(rb.Checked)
            {
                _TransactionType = (enTransactionType) Convert.ToInt32(rb.Tag.ToString());
            }
        }

        void onStockLevelChanged(object sender , clsSupplierProducts.TransactionEventArgs e)
        {
            clsSupplierProducts c = sender as clsSupplierProducts;
            string Message = $"To {c.Supplier.Email}\n" +
                $"Your Product: {c.Product.ProductName} Has Reach a {e.StockLevel}";

            MessageBox.Show($"Simulating Sending email to the supplier:\n"
                +Message , "" , MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Incorrect data ,Check the red pops" , "",
                    MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            int Quantity = Convert.ToInt32(txtQuantity.Text);
            Quantity = (_TransactionType == enTransactionType.Out) ? -1*Quantity : Quantity;
            ctrlShowSuppliers_ProductInfo1.Supplier_sProduct.Subscribe(onStockLevelChanged);
            if (ctrlShowSuppliers_ProductInfo1.Supplier_sProduct.AddOrRemoveFromStock(Quantity, clsGlobal.CurrentUser.PersonID.Value))
            {
                groupBox1.Enabled = false;
                ctrlShowSuppliers_ProductInfo1.UpdateNumberOfProduct();
                MessageBox.Show("Transaction Done", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Transaction Failed" , "",MessageBoxButtons.OK,MessageBoxIcon.Error );
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
