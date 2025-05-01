using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Users
{
    public partial class frmUserInfo : clsBaseForm
    {
        public frmUserInfo(uint UserID)
        {

            InitializeComponent();
            ctrlShowUserInfo1.Find(UserID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
