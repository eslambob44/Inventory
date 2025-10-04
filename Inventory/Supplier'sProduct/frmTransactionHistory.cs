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
    public partial class frmTransactionHistory : clsBaseForm
    {

        uint Supplier_sProductID;
        public frmTransactionHistory(uint Supplier_sProductID)
        {
            InitializeComponent();
            this.Supplier_sProductID = Supplier_sProductID;
        }

        private void frmTransactionHistory_Load(object sender, EventArgs e)
        {
            ctrlShowSuppliers_ProductInfo1.Find(Supplier_sProductID);
            if(ctrlShowSuppliers_ProductInfo1 == null)
            {
                this.Close();
            }
            dgvTransactions.DataSource = ctrlShowSuppliers_ProductInfo1.Supplier_sProduct.ListTransactions();
            lblRecords.Text = "#Records: " + dgvTransactions.Rows.Count;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
