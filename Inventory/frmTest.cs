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
            _LoadFlowLayoutPanel();
        }


        void _LoadFlowLayoutPanel()
        {
            flowLayoutPanel1.Controls.Clear();
            DataTable dt = clsProduct.ListProductsID();
            List<ctrlShortProductInfo> li = new List<ctrlShortProductInfo>();
            Parallel.For(0, dt.Rows.Count, (i) =>
            {
                ctrlShortProductInfo ctrl = new ctrlShortProductInfo();
                uint ProductID = (uint)(long)dt.Rows[i][0];
                ctrl.Find(ProductID);
                li.Add(ctrl);
            }
            );

            flowLayoutPanel1.Controls.AddRange(li.ToArray());
            lblRecords.Text = "#Records: "+flowLayoutPanel1.Controls.Count;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _LoadFlowLayoutPanel();
            var Controls = flowLayoutPanel1.Controls.Cast<ctrlShortProductInfo>().ToList();
            List<ctrlShortProductInfo> li = new List<ctrlShortProductInfo> ();
            
            Parallel.ForEach(Controls, (control) =>
            {
            if (control.Product.ProductName.ToLower().Contains(textBox1.Text.ToLower()))
                {
                    li.Add(control);
                }
            });
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.AddRange(li.ToArray());
            

        }
    }
}
