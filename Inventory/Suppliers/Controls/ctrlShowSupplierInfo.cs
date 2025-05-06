using Business_Layer;
using Inventory.Users;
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
    public partial class ctrlShowSupplierInfo : clsBaseControl
    {
        clsSupplier _Supplier;
        public clsSupplier Supplier { get { return _Supplier; } }
        public uint? SupplierID { get { return _Supplier?.SupplierID; } }
        public ctrlShowSupplierInfo()
        {
            InitializeComponent();
        }

        public class SupplierEventArgs : EventArgs
        {
            public uint? SupplierID { get; }
            public SupplierEventArgs(uint? supplierID)
            {
                SupplierID = supplierID;
            }
        }

        public event EventHandler<SupplierEventArgs> onSupplierChanged;
        protected void onSupplierChangedHandler(uint? SupplierID)
        {
            onSupplierChangedHandler(this, new SupplierEventArgs(SupplierID));
        }

        protected void onSupplierChangedHandler(object sender , SupplierEventArgs e)
        {
            onSupplierChanged?.Invoke(this, new SupplierEventArgs(SupplierID));
        }

        public string Message { get; set; } = "Cannot find supplier";


        public void Find(string SupplierName)
        {
            Find(() => { return clsSupplier.Find(SupplierName); });
        }

        public void Find(uint SupplierID)
        {
            Find(() => { return clsSupplier.Find(SupplierID); });
        }


        public void Find(Func<clsSupplier> GetSupplier)
        {
            _Supplier = GetSupplier?.Invoke();
            if( _Supplier == null )
            {
                MessageBox.Show(Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadEmptySupplier();
            }
            else
            {
                _LoadForm();
            }

            onSupplierChangedHandler(_Supplier?.SupplierID);
        }

        public void LoadEmptySupplier()
        {
            lblSupplierID.Text = "??";
            lblSupplierName.Text = "??";
            lblEmail.Text = "??";
            lblCreatedUser.Text = "??";
            llblShowUserInfo.Visible = false;
        }

        private void _LoadForm()
        {
            lblSupplierID.Text = Supplier.SupplierID.ToString();
            lblSupplierName.Text = Supplier.SupplierName;
            lblEmail.Text = (Supplier.Email??"No Email");
            lblCreatedUser.Text = Supplier.CreatedUser.UserName;
            llblShowUserInfo.Visible = true;
        }

        private void llblShowUserInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(_Supplier.CreatedUserID);
            frm.ShowDialog();
        }
    }
}
