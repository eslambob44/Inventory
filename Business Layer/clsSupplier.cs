using Data_Access_Layer;
using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
    public class clsSupplier
    {
        enum enMode { AddNew , Update}
        private enMode _Mode;
        public uint SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string Email { get; set; }
        public uint CreatedUserID { get; set; }
        public clsUser CreatedUser { get; private set; }

        public clsSupplier() 
        {
            _Mode  = enMode.AddNew;
            
        }

        private clsSupplier(uint supplierID , string SupplierName , string Email , uint CreatedUserID)
        {
            _Mode = enMode.Update;
            this.SupplierID = supplierID;
            this.SupplierName = SupplierName;
            this.Email = Email;
            this.CreatedUserID = CreatedUserID;
            CreatedUser = clsUser.Find(CreatedUserID);

        }

        static public clsSupplier Find(uint SupplierID)
        {
            string Email, SupplierName;
            Email = SupplierName = null;
            uint? CreatedUserID = null;
            if (clsSupplierData.Find(SupplierID, ref SupplierName, ref Email, ref CreatedUserID))
            {
                return new clsSupplier(SupplierID, SupplierName, Email, CreatedUserID.Value);
            }
            else return null;
        }

        static public clsSupplier Find(string SupplierName)
        {
            string Email = null;
            uint? CreatedUserID, SupplierID;
            CreatedUserID=SupplierID= null;
            if (clsSupplierData.Find(SupplierName,ref SupplierID , ref Email , ref CreatedUserID))
            {
                return new clsSupplier(SupplierID.Value, SupplierName, Email, CreatedUserID.Value);
            }
            else return null;
        }

        static public bool Delete(uint  SupplierID)
        {
            return clsSupplierData.Delete(SupplierID);
        }

        static public DataTable List()
        {
            return clsSupplierData.List();
        }

        async static public Task<DataTable> ListAsync()
        {
            return await clsSupplierData.ListAsync();
        }

        static public bool IsSupplierExists(string SupplierName)
        {
            return clsSupplierData.IsSupplierExists(SupplierName);
        }

        static public bool IsUsedEmail(string Email)
        {
            return clsSupplierData.IsUsedEmail(Email);
        }


        static clsSupplier()
        {
            clsSupplierData.OnErrorOccur += clsLogger.Log;
            clsLogger.SourceName =  ConfigurationManager.AppSettings["SourceName"];
        }

        private bool _AddNew()
        {
            uint? SupplierID = clsSupplierData.Insert(SupplierName,Email,CreatedUserID);
            if (SupplierID != null)
            {
                this.SupplierID = SupplierID.Value;
                return true;
            }
            else return false;
        }
        private bool _Update()
        {
            return clsSupplierData.Update(SupplierID,SupplierName,Email);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else return false;
                case enMode.Update:
                    return _Update();
                default: return false;
            }
        }
    }
}
