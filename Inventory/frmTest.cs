using Business_Layer;
using Inventory.Products.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory
{
    public partial class frmTest : clsBaseForm
    {
        public frmTest()
        {
            InitializeComponent();
        }

        

        private void frmTest_Load(object sender, EventArgs e)
        {
            ctrlShowSuppliers_ProductInfo1.Find(5);
        }


       
       
    }
}
