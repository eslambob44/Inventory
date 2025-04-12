using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
namespace Data_Access_Layer
{
    static internal class clsDataAccessSettings
    {
        static public string ConnectionString { get; } = ConfigurationManager.AppSettings["ConnectionString"];


    }
}
