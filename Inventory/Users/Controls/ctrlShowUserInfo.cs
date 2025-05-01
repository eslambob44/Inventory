using DVLD_BusinessLayer;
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
    public partial class ctrlShowUserInfo : clsBaseControl
    {
        public ctrlShowUserInfo()
        {
            InitializeComponent();
        }

        public clsUser User { get; private set; }

        uint? _UserID = null;
        public uint? UserID { get { return _UserID; } }


        public string ErrorMessage { get; set; } = "Cannot find user with this id";
        public void Find(uint UserID)
        {
            User = clsUser.Find(UserID);
            if (User == null)
            {
                MessageBox.Show(ErrorMessage, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadEmptyForm();
                return;
            }
            else
            {
                _UserID = UserID;
                _LoadForm();
            }


        }
        void _LoadForm()
        {
            lblUserID.Text = _UserID.ToString();
            lblUserName.Text = User.UserName;
            lblIsActive.Text = (User.IsActive.Value) ? "Yes" : "No";
            ctrlShowPersonInfo1.FindPerson(User.PersonID.Value);
        }

        public void LoadEmptyForm()
        {
            lblUserID.Text = "??";
            lblUserName.Text = "??";
            lblIsActive.Text = "??";
            ctrlShowPersonInfo1.LoadEmptyPerson();
        }
    }
}
