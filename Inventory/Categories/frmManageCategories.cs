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
    public partial class frmManageCategories : clsBaseForm
    {
        public frmManageCategories()
        {
            LoadFormAsync();
        }

        async void LoadFormAsync()
        {
            Task<DataTable> task = clsCategory.ListAsync();
            InitializeComponent();
            dtCategories = await task;
        }

        DataTable _dtCategories;
        DataTable dtCategories
        {
            get
            {
                return _dtCategories;
            }
            set
            {
                _dtCategories = value;
                _LoadDGV();
            }
        }

        void _LoadDGV()
        {
            dgvCategories.DataSource = _dtCategories.DefaultView;
            
        }


        private void frmManageCategories_Load(object sender, EventArgs e)
        {
            dgvCategories.DataSource = clsCategory.List();
        }
        ushort GetSelectedCategoryID()
        {
            return Convert.ToUInt16(dgvCategories.SelectedRows[0].Cells["Category ID"].Value.ToString());
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditCategory frm = new frmAddEditCategory();
            frm.ShowDialog();
            dtCategories = clsCategory.List();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ushort CategoryID = GetSelectedCategoryID();
            frmAddEditCategory frm = new frmAddEditCategory(CategoryID);
            frm.ShowDialog();
            dtCategories = clsCategory.List();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
