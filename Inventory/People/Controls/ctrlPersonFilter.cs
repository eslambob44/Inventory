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

namespace Inventory.People.Controls
{
    public partial class ctrlPersonFilter : clsBaseControl
    {
        public ctrlPersonFilter()
        {
            InitializeComponent();
        }

        enum enFindBy{ NationalNumber , PersonID }
        enFindBy _FindBy = enFindBy.NationalNumber;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FindBy = (enFindBy)cbFind.SelectedIndex;
            txtFind.Clear();
        }

        public uint? PersonID
        {
            get
            {
                return ctrlShowPersonInfo1.PersonID;
            }
        }

        public clsPerson Person
        {
            get
            {
                return ctrlShowPersonInfo1.Person;
            }
        }

        private void txtFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(_FindBy == enFindBy.PersonID)
            {
                if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            if (e.KeyChar == 13)
                btnFind.PerformClick();
        }

        public bool FilterEnabled
        {
            get
            {
                return cbFind.Enabled;
            }
            set
            {
                cbFind.Enabled = value;
                txtFind.Enabled = value;
                btnFind.Enabled = value;
            }
        }

        public void FindPerson(uint PersonID)
        {
            cbFind.SelectedIndex = (int)enFindBy.PersonID;
            txtFind.Text = PersonID.ToString();
            btnFind.PerformClick();
        }

        public event EventHandler<ctrlShowPersonInfo.FindPersonEventArgs> FindPersonEventHandler;

        private void ctrlShowPersonInfo1_FindPersonEventHandler(object sender, ctrlShowPersonInfo.FindPersonEventArgs e)
        {
            FindPersonEventHandler?.Invoke(this, e);
        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {
            btnFind.Enabled = !string.IsNullOrWhiteSpace(txtFind.Text);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if(_FindBy == enFindBy.PersonID)
            {
                ctrlShowPersonInfo1.FindPerson(uint.Parse(txtFind.Text));
            }
            else
            {
                ctrlShowPersonInfo1.FindPerson(txtFind.Text);
            }
            
        }

        private void clsPersonFilter_Load(object sender, EventArgs e)
        {
            cbFind.SelectedIndex = 0;
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.PersonAddOrUpdateDelegate += FindPerson;
            frm.ShowDialog();
        }
    }
}
