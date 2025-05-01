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
using static System.Net.Mime.MediaTypeNames;

namespace Inventory.People
{
    public partial class frmAddEditPerson : clsBaseForm
    {
        clsPerson _Person;
        clsPerson.enGender _Gender = clsPerson.enGender.Male;
        uint? _PersonID = null ;
        enum enMode { AddNew , Update}
        enMode _Mode;
        public frmAddEditPerson()
        {
            InitializeComponent();
        }

        public frmAddEditPerson(uint? PersonID)
        {
            _PersonID = PersonID;
            InitializeComponent();
        }

        void _LoadForm(uint? PersonID) 
        {
            if(PersonID == null)
            {
                _Person = new clsPerson();
                _Mode = enMode.AddNew;
            }
            else
            {
                _Person = clsPerson.Find(PersonID.Value);
                if(_Person == null )
                {
                    MessageBox.Show("Person id is invalid" , "Cannot find person" ,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
                _Mode = enMode.Update;
                _LoadUpdatedForm();
            }
        }

        void _LoadUpdatedForm()
        {
            this.Text = "Update Person";
            lblFormName.Text = "Update Person";
            lblPersonIDval.Text = _Person.ID.ToString();
            txtFirstName.Text  = _Person.FirstName.ToString();
            txtSecondName.Text = _Person.SecondName ?? "";
            txtThirdName.Text = _Person.ThirdName ?? "";
            txtLastName.Text = _Person.LastName;
            txtNationalNumber.Text = _Person.NationalNumber;
            txtPhone.Text = _Person.Phone;
            dtpDateOfBirth.Value = _Person.DateOfBirth.Value;
            if (_Person.Gender == clsPerson.enGender.Male)
                rbGendorMale.Checked = true;
            else
                rbGendorFemale.Checked = true;
            _Gender = _Person.Gender.Value;
            ctrlPersonImage1.SetImage(_Person.ImagePath, _Person.Gender.Value);

        }

        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            
            _LoadForm(_PersonID);
        }

        private void ctrlPersonImage1_EventUserImageChanged(bool obj)
        {
            lblRemoveImage.Visible = obj;
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && ! char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

       

        private void txtEmpty_Validating(object sender, CancelEventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (string.IsNullOrEmpty(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "This field cannot be empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }
        }

        

        private void txtNationalNumber_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNumber.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNumber, "This field cannot be empty");
            }
            else if(IsRepeatedNationalNumber(txtNationalNumber.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNumber, "Used national number try different one");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalNumber, "");
            }

            
        }

        bool IsRepeatedNationalNumber(string NationalNumber)
        {
            switch(_Mode)
            {
                case enMode.Update:
                    return (NationalNumber != _Person.NationalNumber && clsPerson.IsPersonExists(NationalNumber));
                    break;
                case enMode.AddNew:
                    return (clsPerson.IsPersonExists(NationalNumber));
                    break;
                default:
                    return false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ctrlPersonImage1.SetImage(openFileDialog1.FileName, _Gender);
            }
        }

        private void rbGendor_CheckedChanged(object sender, EventArgs e)
        {
            _Gender = (rbGendorMale.Checked) ? clsPerson.enGender.Male : clsPerson.enGender.Female;
            ctrlPersonImage1.SetImage(ctrlPersonImage1.ImageLocation, _Gender);
        }

        void FillPersonInfo()
        {
            _Person.NationalNumber = txtNationalNumber.Text;
            _Person.FirstName = txtFirstName.Text;
            _Person.SecondName = txtSecondName.Text;
            _Person.ThirdName = txtThirdName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.Phone = txtPhone.Text;
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.Gender = _Gender;
            _Person.ImagePath = ctrlPersonImage1.ImageLocation;
        }

        public Action<uint> PersonAddOrUpdateDelegate;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! , check the error pops", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else
            {
                FillPersonInfo();
                if (_Person.Save())
                {
                    string s1 = (_Mode == enMode.AddNew) ? "Added" : "Updated";
                    this.Text = "Update Person";
                    lblFormName.Text = "Update Person";
                    lblPersonIDval.Text = _Person.ID.ToString();
                    MessageBox.Show($"Person {s1} Successfully", ""
                        , MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _Mode = enMode.Update;
                    PersonAddOrUpdateDelegate?.Invoke(_Person.ID.Value);

                }

                else
                {
                    MessageBox.Show("Error happen", ""
                        , MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ctrlPersonImage1.SetImage("", _Gender);
        }

        private void txtFirstName_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if(!string.IsNullOrEmpty(txt.Text))
            {
                txt.Text = Char.ToUpper(txt.Text[0]) + txt.Text.Substring(1);
            }
        }
    }
}
