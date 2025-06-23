using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Controls
{
    public partial class ctrlTextBoxFilter : ctrlTextBoxValidate
    {
        public ctrlTextBoxFilter()
        {
            InitializeComponent();
            IsProcessingFilterNeeded = ValidateType == enValidate.String;
            base.TextChanged += OnTextBoxTextChanged;
            base.onValidateTypeChanged += OnValidateTypeChanged;
        }

        bool IsProcessingFilterNeeded;

        void OnValidateTypeChanged(object sender, EventArgs e)
        {
            IsProcessingFilterNeeded = ValidateType == enValidate.String;
        }

        public string FilterText { get; private set; }

        string ProcessFilter(string filter)
        {
            StringBuilder st = new StringBuilder(filter);
            char[] InvalidChars = { '[', ']', '%', '-', '_', '\\' };
            for (int i = 0; i < st.Length; i++)
            {
                for (int j = 0; j < InvalidChars.Length; j++)
                {
                    if (st[i] == InvalidChars[j])
                    {
                        st = st.Replace(InvalidChars[j].ToString(), $"[{InvalidChars[j]}]", i, 1);
                        i += 2;
                        break;
                    }
                }
            }
            return st.ToString();
        }

        void OnTextBoxTextChanged(object sender, EventArgs e)
        {
            FilterText = this.Text;
            if(IsProcessingFilterNeeded)
            {
                FilterText = ProcessFilter(this.Text);
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }
    }
}
