using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.People
{
    public partial class frmPersonInfo : clsBaseForm
    {
        uint _PersonID;
        public frmPersonInfo(uint PersonID)
        {

            InitializeComponent();
            _PersonID = PersonID;
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPersonInfo_Load(object sender, EventArgs e)
        {
            ctrlShowPersonInfo1.FindPerson(_PersonID);
        }

        private void ctrlShowPersonInfo1_FindPersonEventHandler(object sender, Controls.ctrlShowPersonInfo.FindPersonEventArgs e)
        {
            if(e.PersonID==null)
            {
                MessageBox.Show("Cannot find Person" , "Person is not exists" ,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
    }
}
