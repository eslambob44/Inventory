using Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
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
            base.ApplyFilter(_Filter , _FilterValue , dtPeople.DefaultView , cbFilter.Text);
            lblRecords.Text = $"#Records: {dtPeople.DefaultView.Count}";
        }

        
        public frmManagePeople()
        {
            CreateAsync();
        }

        private async void CreateAsync()
        {
            Task<DataTable> task = clsPerson.ListAsync();
            InitializeComponent();
            
            _dtPeople = await task;
            _LoadDGV();
            cbFilter.SelectedIndex = 0;
            cbGender.SelectedIndex = 0;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        enum enFilter { None , [IntFilter]PersonID , NationalNo , FullName ,[MultipleChoices("All")]Gender}

        enFilter _Filter;
        string _FilterValue = "";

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

            base.ApplyFilter(_Filter, "", _dtPeople.DefaultView);
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            _FilterValue = txtFilter.Text;
            base.ApplyFilter(_Filter , _FilterValue , dtPeople.DefaultView , cbFilter.Text);
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(_Filter == enFilter.PersonID)
            {
                if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void cbGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterValue = cbGender.Text;
            base.ApplyFilter(_Filter, _FilterValue, dtPeople.DefaultView, cbFilter.Text);
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.ShowDialog();
            dtPeople = clsPerson.List();
        }

        uint _GetPersonID()
        {
            return uint.Parse(dgvPeople.SelectedRows[0].Cells["Person ID"].Value.ToString());
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint PersonID = _GetPersonID();
            frmPersonInfo frm = new frmPersonInfo(PersonID);
            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint PersonID = _GetPersonID();
            frmAddEditPerson frm = new frmAddEditPerson(PersonID);
            frm.ShowDialog();
            dtPeople = clsPerson.List();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint PersonID = _GetPersonID();

            if(MessageBox.Show("Are you sure you want to delete this person!" ,
                "" , MessageBoxButtons.YesNo , MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if(clsPerson.Delete(PersonID))
                {
                    dtPeople = clsPerson.List();
                    MessageBox.Show("Person deleted successfully" , "" 
                        , MessageBoxButtons.OK ,MessageBoxIcon.Information );
                    
                }
                else
                {
                    MessageBox.Show("Cannot delete person because it's connected to another entities"
                        ,"" , MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            }
        }
    }
}
