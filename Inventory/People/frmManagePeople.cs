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

namespace Inventory.People
{
    public partial class frmManagePeople : clsBaseForm
    {

        DataTable _dtPeople;
        DataTable dtPeople
        {
            get
            {
                return _dtPeople;
            }
            set
            {
                _dtPeople = value;
                _LoadDGV();
            }
        }

        void _LoadDGV()
        {
            dgvPeople.DataSource = _dtPeople.DefaultView;
            lblRecords.Text = "#Records: "+dgvPeople.Rows.Count.ToString();
        }

        
        public frmManagePeople()
        {
            InitializeComponent();
            dtPeople = clsPerson.List();
            cbFilter.SelectedIndex = 0;
            cbGender.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        enum enFilter { None , PersonID , NationalNo , FullName , Gender}

        enFilter _Filter;
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _Filter = (enFilter)cbFilter.SelectedIndex;

            switch(_Filter)
            {
                case enFilter.None :
                    cbGender.Visible = false;
                    txtFilter.Visible = false;
                    break;
                case enFilter.Gender:
                    cbGender.Visible = true;
                    txtFilter.Visible = false;
                    cbGender.SelectedIndex = 0;
                    break;
                default:
                    cbGender.Visible = false;
                    txtFilter.Visible = true;
                    txtFilter.Text = "";
                    break;
            }

            
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(_Filter == enFilter.PersonID)
            {
                if(!char.IsDigit(e.KeyChar) && char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void cbGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
