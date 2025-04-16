using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory
{
    public class clsBaseForm : Form
    {
        public clsBaseForm()
        {
            this.Font = new Font("Segoe UI", 12);
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.BackColor = Color.White;
            this.Icon = Icon.ExtractAssociatedIcon("D:\\programmin\\first jorney\\Inventory\\Icons\\package.ico");
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            this.StartPosition = FormStartPosition.CenterParent;
        }
        
    }
}
