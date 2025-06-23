using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Controls
{
    public partial class ctrlTextBoxValidate : TextBox
    {
        public ctrlTextBoxValidate()
        {
            InitializeComponent();
            this.KeyPress += _ValidateOnKeyPress;
        }

        public enum enValidate { Int , String , Float }
        private enValidate _ValidateType  = enValidate.Int;

        public event EventHandler<EventArgs> onValidateTypeChanged;
        public enValidate ValidateType
        {
            get { return _ValidateType; }
            set
            {
                _ValidateType = value;
                this.Clear();
                onValidateTypeChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        void _ValidateOnKeyPress(object sender, KeyPressEventArgs e)
        {
            bool IsNotValid = false;
            if(_ValidateType != enValidate.String)
            {
                IsNotValid = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));
                if(_ValidateType == enValidate.Float&& e.KeyChar == '.')
                {

                    IsNotValid &= ( this.Text.IndexOf('.') != -1);
                }
            }
            e.Handled = IsNotValid;

        }

        

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }
    }
}
