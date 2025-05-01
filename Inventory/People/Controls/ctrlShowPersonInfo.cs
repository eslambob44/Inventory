using Business_Layer;
using Inventory.Properties;
using Inventory.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.People.Controls
{
    public partial class ctrlShowPersonInfo : clsBaseControl
    {
        clsPerson _Person;

        public uint? PersonID
        {
            get
            {
                return _Person?.ID;
            }
        }

        public clsPerson Person
        {
            get
            {
                return _Person;
            }
        }

        public string ErrorMessage { get; set; } = "Person ID is not exists!";
        public ctrlShowPersonInfo()
        {
            InitializeComponent();
            
        }

        public class FindPersonEventArgs : EventArgs
        {
            public uint? PersonID;

            public FindPersonEventArgs(uint ? personID)
            {
                PersonID = personID;
            }   
        }

        public event EventHandler<FindPersonEventArgs> FindPersonEventHandler;

       
        

        public void FindPerson(uint PersonID)
        {
            _FindPerson(() => { return clsPerson.Find(PersonID); });
        }

        public void FindPerson(string NationalNo)
        {
            _FindPerson(() => { return clsPerson.Find(NationalNo); } );
        }

        private void _FindPerson(Func<clsPerson> func)
        {
            _Person = func?.Invoke();
            

            bool IsFound = _Person != null;
            if (!IsFound)
            {
                LoadEmptyPerson();
                MessageBox.Show(ErrorMessage, "Person not found", MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                
            }
            else
            {
                _LoadControl();
            }
            FindPersonEventHandler?.Invoke(this, new FindPersonEventArgs(_Person?.ID));
        }

        private void ctrlShowPersonInfo_Load(object sender, EventArgs e)
        {
            
        }

        public void LoadEmptyPerson()
        {
            lblPersonID.Text = "??";
            lblFullName.Text = "??";
            lblNationalNo.Text = "??";
            lblGendor.Text = "??";
            lblDateOfBirth.Text = "??";
            lblPhone.Text = "??";
            ctrlPersonImage1.SetImage(null, clsPerson.enGender.Male);
        }

        void _LoadControl()
        {
            lblPersonID .Text = _Person.ID.ToString();
            lblFullName .Text = _Person.FullName.ToString();
            lblNationalNo.Text = _Person.NationalNumber.ToString();
            lblGendor.Text = _Person.Gender.ToString();
            lblDateOfBirth.Text = clsFormat.Format(_Person.DateOfBirth.Value);
            lblPhone.Text = _Person.Phone.ToString();
            ctrlPersonImage1.SetImage(_Person.ImagePath, _Person.Gender.Value);
            pbGendor.Image = (_Person.Gender == clsPerson.enGender.Male) ?
                Resources.Man_32 : Resources.Woman_32;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(_Person.ID);
            frm.PersonAddOrUpdateDelegate += FindPerson;
            frm.ShowDialog();
        }
    }
}
