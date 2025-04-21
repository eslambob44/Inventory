using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Util
{
    static internal class clsFormat
    {
        static public string Format(DateTime dt)
        {
            return dt.ToString("yyyy-MM-dd");
        }

    }
}
