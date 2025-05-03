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

namespace Inventory.Categories
{
    public partial class frmAddEditCategory : clsBaseForm
    {
        public frmAddEditCategory()
        {
            InitializeComponent();
        }
        enum enMode { AddNew , Update}
        enMode _Mode;

        ushort? _CategoryID = null;
        clsCategory _Category = null;
        public frmAddEditCategory(ushort categoryID)
        {
            InitializeComponent();
            _CategoryID = categoryID;
        }



        void _LoadForm()
        {
            if(_CategoryID != null)
            {
                _Category = clsCategory.Find(_CategoryID.Value);
                if(_Category == null)
                {
                    MessageBox.Show("Cannot find category" ,"" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    _LoadUpdatedForm();
                    _Mode = enMode.Update;
                }
            }
            else
            {
                _Category=new clsCategory();
                _Mode = enMode.AddNew;
            }
        }

        void _LoadUpdatedForm()
        {
            _LoadUpdatedFormTitle();
            lblCategoryID.Text = _Category.CategoryID.ToString();
            txtCategoryName.Text = _Category.Name;
            txtCategoryDescription.Text = _Category.Description;
        }

        void _LoadUpdatedFormTitle()
        {
            this.Text = "Update Category";
            lblFormName.Text = "Update Category";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some field are required check red pops to see the errors!"
                    ,"Invalid input" , MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            _Category.Name = txtCategoryName.Text;
            _Category.Description = txtCategoryDescription.Text;
            if(_Category.Save())
            {
                
                string State = (_Mode == enMode.AddNew) ? "Added" : "Updated";
                _Mode = enMode.Update;
                _LoadUpdatedFormTitle();
                MessageBox.Show($"Category {State} Successfully");

            }
            else
            {
                string State = (_Mode == enMode.AddNew) ? "Add" : "Update";
                MessageBox.Show($"Failed to {State} category" , "" , 
                    MessageBoxButtons.OK,MessageBoxIcon.Error );
            }
        }

        private void txtCategoryName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtCategoryName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCategoryName, "This field cannot be empty");
            }
            else
            {
                e.Cancel= false;
                errorProvider1.SetError(txtCategoryName, "");
            }
        }

        private void frmAddEditCategory_Load(object sender, EventArgs e)
        {
            _LoadForm();
        }
    }
}
