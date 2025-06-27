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
    public partial class frmShowProductInfo : clsBaseForm
    {
        public frmShowProductInfo(uint ProductID)
        {
            InitializeComponent();
            ctrlProductInfo1.Find(ProductID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
