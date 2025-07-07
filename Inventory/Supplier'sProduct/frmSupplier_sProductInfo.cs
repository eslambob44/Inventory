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
    public partial class frmSupplier_sProductInfo : clsBaseForm
    {
        public frmSupplier_sProductInfo(uint ID)
        {
            InitializeComponent();
            ctrlShowSuppliers_ProductInfo1.Find(ID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
