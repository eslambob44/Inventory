using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory
{
    [AttributeUsage(AttributeTargets.Field , AllowMultiple = false)]
    public class IntFilterAttribute : Attribute
    {

    }

    [AttributeUsage(AttributeTargets.Field , AllowMultiple = false)]
    public class MultipleChoicesAttribute : Attribute
    {
        public string DefaultChoice;

        public MultipleChoicesAttribute(string DefaultChoice)
        {
            this.DefaultChoice = DefaultChoice;
        }
    }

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

        public void ApplyFilter<TEnum>(TEnum ENUM , string Value , DataView dv , string ColumnName = null)
        {
            if(string.IsNullOrEmpty(Value) || string.IsNullOrEmpty(ColumnName))
            {
                dv.RowFilter = "";
                return;
            }
            if (ENUM == null || !ENUM.GetType().IsEnum)
                return;

            string Filter = _GetFilter(ENUM , Value , ColumnName);
            dv.RowFilter = Filter;
            

        }

        private string _GetFilter<TEnum>(TEnum ENUM , string Value , string ColumnName)
        {
            FieldInfo Field = ENUM.GetType().GetField(ENUM.ToString());
            string Filter = null;
            if(Field.GetCustomAttribute(typeof(IntFilterAttribute) , false)!=null)
            {
                Filter = $"Convert({ColumnName} , 'System.String') LIKE '%{Value}%'";
            }
            else if(Field.GetCustomAttribute(typeof(MultipleChoicesAttribute) , false)!=null)
            {
                MultipleChoicesAttribute attribute = 
                    (MultipleChoicesAttribute)Field.GetCustomAttribute(typeof(MultipleChoicesAttribute) , false);
                string DefaultChoice = attribute.DefaultChoice;
                if(Value != DefaultChoice)
                {
                    Filter = $"[{ColumnName}] = '{Value}'";
                }
            }
            else
            {
                Filter = $"[{ColumnName}] LIKE '{Value}%'";
            }
            return Filter ;
        }
        
    }
}
