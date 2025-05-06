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
    public partial class frmSupplierInfo : clsBaseForm
    {
        public frmSupplierInfo(uint SupplierID)
        {
            InitializeComponent();
            ctrlShowSupplierInfo1.Find(SupplierID);
        }

        public frmSupplierInfo(string SupplierName)
        {
            InitializeComponent();
            ctrlShowSupplierInfo1.Find(SupplierName);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSupplierInfo_Load(object sender, EventArgs e)
        {
            if(ctrlShowSupplierInfo1.Supplier == null)
            {
                this.Close();
            }
        }
    }
}
