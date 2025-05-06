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

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class NoneAttribute : Attribute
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
        /// <summary>
        /// apply filter to data grid view
        /// </summary>
        /// <param name="ENUM"> filter enum </param>
        /// <param name="Value"> filter value </param>
        /// <param name="dv"> data view connected to data grid view </param>
        /// <param name="ColumnName"> column name to filter on </param>
        /// <exception cref="Exception"> exception if enum is null </exception>
        public void ApplyFilter(Enum ENUM , string Value , DataView dv , string ColumnName = null)
        {

            if (ENUM == null )
            {
                throw new Exception("object is null or not enum");
                return;
            }
            if (string.IsNullOrEmpty(Value) || string.IsNullOrEmpty(ColumnName))
            {
                dv.RowFilter = "";
                return;
            }

            

            string Filter = _GetFilter(ENUM , Value , ColumnName);
            dv.RowFilter = Filter;
            

        }

        private string _GetFilter(Enum ENUM , string Value , string ColumnName)
        {
            FieldInfo Field = ENUM.GetType().GetField(ENUM.ToString());
            string Filter = null;
            if (Field.GetValue(ENUM).ToString() == "None") return "";
            if(Field.GetCustomAttribute(typeof(NoneAttribute), false) != null )
            {
                return "";
            }
            if(Field.GetCustomAttribute(typeof(IntFilterAttribute) , false)!=null)
            {
                Filter = $"Convert([{ColumnName}] , 'System.String') = '{Value}'";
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
