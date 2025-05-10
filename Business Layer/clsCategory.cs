using Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
    public class clsCategory
    {
        enum enMode { AddNew , Update}

        enMode _Mode;
        public ushort CategoryID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        /// <summary>
        /// Use this constructor to get new category object
        /// </summary>
        public clsCategory() 
        {
            _Mode = enMode.AddNew;
        }

        private clsCategory( ushort categoryID, string name, string description)
        {
            _Mode = enMode.Update;
            CategoryID = categoryID;
            Name = name;
            Description = description;
        }
        /// <summary>
        /// find Category by id
        /// </summary>
        /// <param name="CategoryID"></param>
        /// <returns></returns>
        static public clsCategory Find(ushort CategoryID)
        {
            string Name , Description ;
            Name = Description = null;
            if (clsCategoryData.Find(CategoryID, ref Name, ref Description))
            {
                return new clsCategory(CategoryID, Name, Description);
            }
            else return null;
        }
        /// <summary>
        /// Find Category by name
        /// </summary>
        /// <param name="CategoryName"></param>
        /// <returns></returns>
        static public clsCategory Find(string CategoryName)
        {
            string  Description = null;
            ushort CategoryID = 0;    
            if (clsCategoryData.Find(CategoryName, ref CategoryID, ref Description))
            {
                return new clsCategory(CategoryID, CategoryName, Description);
            }
            else return null;
        }
        /// <summary>
        /// delete category by id
        /// </summary>
        /// <param name="CategoryName"></param>
        /// <returns>if the deletion process is succeeded</returns>
        static public bool Delete(string CategoryName)
        {
            return clsCategoryData.Delete(CategoryName);
        }

        /// <summary>
        /// delete category by name
        /// </summary>
        /// <param name="CategoryName"></param>
        /// <returns>if the deletion process is succeeded</returns>
        static public bool Delete(ushort CategoryID)
        {
            return clsCategoryData.Delete(CategoryID);
        }

        static clsCategory()
        {
            clsCategoryData.OnErrorOccur += clsLogger.Log;
            clsLogger.SourceName = clsLogger.SourceName = ConfigurationManager.AppSettings["SourceName"];
        }
        /// <summary>
        /// list categories
        /// </summary>
        /// <returns></returns>
        static public DataTable List()
        {
            return clsCategoryData.List();
        }
        /// <summary>
        /// list categories asynchronously
        /// </summary>
        /// <returns></returns>
        async static public Task<DataTable> ListAsync()
        {
            return await clsCategoryData.ListAsync();
        }

        private bool _AddNew()
        {
            ushort? ID = clsCategoryData.Insert(Name, Description);
            if(ID.HasValue)
            {
                this.CategoryID = ID.Value;
                return true;
            }
            else return false;
        }
        private bool _Update()
        {
            return clsCategoryData.Update(CategoryID,Name,Description);
        }
        /// <summary>
        /// save current object into database
        /// </summary>
        /// <returns>if succeeded or not</returns>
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
                default:
                    return false;
            }
        }
    }
}
