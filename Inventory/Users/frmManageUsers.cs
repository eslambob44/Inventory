using DVLD_BusinessLayer;
using Inventory;
using Inventory.People;
using Inventory.Users;
using Inventory.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Users
{
    public partial class frmManageUsers : clsBaseForm
    {
        public frmManageUsers()
        {
            _LoadAsync();
        }

        async void _LoadAsync()
        {
            Task<DataTable> LoadUsersAction = clsUser.ListUsersAsync();
            InitializeComponent();

            dtUsers = await LoadUsersAction;
            cbFilter.SelectedIndex = 0;
            cbIsActive.SelectedIndex = 0;

        }

        DataTable _dtUsers;
        DataTable dtUsers
        {
            get { return _dtUsers; }
            set
            {
                _dtUsers = value;
                _LoadDGV(_dtUsers.DefaultView);
            }
        }
        enum enFilter { None, [IntFilter]UserID, UserName, [IntFilter]PersonID, FullName, [MultipleChoices("All")]IsActive };
        enFilter _Filter = enFilter.None;
        string _FilterValue = "";

        void _LoadDGV(DataView dvUsers)
        {
            dgvUsers.DataSource = dtUsers.DefaultView;
            lblRecords.Text = "#Records:" + dgvUsers.RowCount;
            base.ApplyFilter(_Filter,_FilterValue,dvUsers,cbFilter.Text);
        }

        

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialog();
            dtUsers = clsUser.ListUsers();
        }

        uint? GetUserIDFromDGV()
        {
            if (dgvUsers.Rows.Count != 0)
                return Convert.ToUInt32(dgvUsers.SelectedRows[0].Cells["User ID"].Value.ToString());
            else return null;
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialog();
            dtUsers = clsUser.ListUsers();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint? UserID = GetUserIDFromDGV();
            if (UserID .HasValue)
            {
                frmAddEditUser frm = new frmAddEditUser(UserID.Value);
                frm.ShowDialog();
                dtUsers = clsUser.ListUsers();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint? UserID = GetUserIDFromDGV();
            if(UserID.Value == clsGlobal.CurrentUser.UserID)
            {
                MessageBox.Show("Cannot delete the current user" , "" ,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (UserID != null)
            {
                
                if (MessageBox.Show("Are you sure you want to delete this user", "",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (clsUser.DeleteUser(UserID.Value))
                    {
                        dtUsers = clsUser.ListUsers();
                        MessageBox.Show("User Deleted Successfully");
                    }
                    else
                    {
                        MessageBox.Show("user is connected with other operations cannot delete",
                            "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint? UserID = GetUserIDFromDGV();
            if (UserID .HasValue)
            {
                frmUserInfo frm = new frmUserInfo(UserID.Value);
                frm.ShowDialog();
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uint? UserID = GetUserIDFromDGV();
            if (UserID.HasValue)
            {
                frmChangeUserPassword frm = new frmChangeUserPassword(UserID.Value);
                frm.ShowDialog();
            }
        }
        void _ShowFilterControl()
        {
            if (_Filter == enFilter.IsActive)
            {
                mtxtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0;
            }
            else if (cbFilter.SelectedIndex != (int)enFilter.None)
            {
                mtxtFilter.Visible = true;
                cbIsActive.Visible = false;
                mtxtFilter.Clear();
            }
            else
            {
                mtxtFilter.Visible = false;
                cbIsActive.Visible = false;
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _Filter = (enFilter)cbFilter.SelectedIndex;
            _ShowFilterControl();


            _FilterValue = "";
            base.ApplyFilter(_Filter,_FilterValue,_dtUsers.DefaultView,cbFilter.Text);
        }

        

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbIsActive.SelectedIndex == 0) _FilterValue = "All";
            else if (cbIsActive.SelectedIndex == 1) _FilterValue = true.ToString();
            else _FilterValue = false.ToString();

            base.ApplyFilter(_Filter, _FilterValue, _dtUsers.DefaultView, cbFilter.Text);
        }

        private void mtxtFilter_TextChanged(object sender, EventArgs e)
        {
            _FilterValue = mtxtFilter.Text;
            base.ApplyFilter(_Filter, _FilterValue, _dtUsers.DefaultView, cbFilter.Text);
        }



        private void mtxtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_Filter == enFilter.UserID || _Filter == enFilter.PersonID)
                e.Handled = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));

        }

        
    }
}
