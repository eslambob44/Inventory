using DVLD_BusinessLayer;
using Inventory.Util;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Login
{
    public partial class frmLogin : clsBaseForm
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        

        string UserNameValueName = "UserName";
        string PasswordValueName = "Password";
        string keyPath = @"SOFTWARE\Inventory\Login";
        void RememberUser()
        {
            try
            {
                Registry.SetValue(Registry.CurrentUser.Name + "\\" + keyPath, UserNameValueName, txtUserName.Text, RegistryValueKind.String);
                Registry.SetValue(Registry.CurrentUser.Name + "\\" + keyPath, PasswordValueName, txtPassword.Text, RegistryValueKind.String);
            }
            catch { }

        }
        void ForgetUser()
        {
            using (RegistryKey Key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\DVLD\\Login", true))
            {
                if (Key != null)
                {
                    Key.DeleteValue(UserNameValueName, false);
                    Key.DeleteValue(PasswordValueName, false);
                }
            }
        }



        void LoadRememberedUser()
        {
            string UserName, Password;
            try
            {
                UserName = (string)Registry.GetValue(Registry.CurrentUser.Name + "\\" + keyPath, UserNameValueName, null);
                Password = (string)Registry.GetValue(Registry.CurrentUser.Name + "\\" + keyPath, PasswordValueName, null);
            }
            catch
            {
                return;
            }

            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
            { return; }

            else
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                chkRemember.Checked = true;
                btnLogin.Focus();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            LoadRememberedUser();
        }

        private void txt_Validating(object sender, CancelEventArgs e)
        {
            TextBox txt = sender as TextBox;
            if(string.IsNullOrEmpty(txt.Text))
            {
                errorProvider1.SetError(txt, "this field cannot be empty");
                e.Cancel = true;
            }    
            else
            {
                errorProvider1.SetError(txt, "");
                e.Cancel = false;
            }
        }

        byte NumberOfRemainingTries = Convert.ToByte(ConfigurationManager.AppSettings["LoginTries"]);

        private void btnLogin_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some fields are required!" , "Invalid input",
                    MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            clsGlobal.CurrentUser = clsUser.Find(txtUserName.Text, txtPassword.Text);
            if(clsGlobal.CurrentUser == null)
            {
                MessageBox.Show("User name or password is invalid", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if(!clsGlobal.CurrentUser.IsActive.Value)
            {
                MessageBox.Show("User is not active , Please contact your admin", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (chkRemember.Checked) RememberUser();
            else ForgetUser();

            frmMain frm = new frmMain();
            frm.ShowDialog();

        }
    }
}
