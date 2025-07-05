using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Suppliers.Controls
{
    public partial class ctrlSupplierFilter : clsBaseControl
    {
        public ctrlSupplierFilter()
        {
            InitializeComponent();
            cbFind.SelectedIndex = 0;
        }

        enum enFind { SupplierName , SupplierID}
        enFind _Find;

        public uint? SupplierID
        {
            get
            {
                return ctrlShowSupplierInfo1.SupplierID;
            }
        }

        public bool FilterEnabled
        {
            get
            {
                return panel1.Enabled;
            }
            set
            {
                panel1.Enabled = value;
            }
        }

        public clsSupplier Supplier
        {
            get
            {
                return ctrlShowSupplierInfo1.Supplier;
            }
        }

        void GetNewSupplier(uint SupplierID)
        {
            txtFind.Text = SupplierID.ToString();
            cbFind.SelectedIndex = (int)enFind.SupplierID;
            btnFind.PerformClick();
        }


        public void Find(uint SupplierID)
        {
            cbFind.SelectedIndex = (int)enFind.SupplierID;
            txtFind.Text = SupplierID.ToString();
            btnFind.PerformClick();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditSupplier frm = new frmAddEditSupplier();
            frm.ShowDialog();
        }

        private void cbFind_SelectedIndexChanged(object sender, EventArgs e)
        {
            _Find = (enFind)cbFind.SelectedIndex;
            txtFind.Text = "";
        }

        private void txtFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if((int)e.KeyChar == 13)
            {
                btnFind.PerformClick();
                return;
            }

            if(_Find == enFind.SupplierID)
            {
                e.Handled = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));
            }


        }

        private void txtFind_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtFind.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFind, $"empty search please enter {_Find.ToString()}");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFind, "");
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if(ValidateChildren())
            {
                if(_Find == enFind.SupplierID)
                {
                    ctrlShowSupplierInfo1.Find(Convert.ToUInt32(txtFind.Text));
                }
                else
                {
                    ctrlShowSupplierInfo1.Find(txtFind.Text);
                }
            }
        }

        public event EventHandler<ctrlShowSupplierInfo.SupplierEventArgs> onSupplierChanged;
        private void ctrlShowSupplierInfo1_onSupplierChanged(object sender, ctrlShowSupplierInfo.SupplierEventArgs e)
        {
            onSupplierChanged?.Invoke(this, e);
        }
    }
}
