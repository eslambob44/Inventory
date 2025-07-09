using Data_Access_Layer;
using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace Business_Layer
{
    public class clsProduct
    {
        enum enMode { AddNew , Update}
        enMode _Mode;
        public uint ProductID { get; private set; }
        public string ProductName { get; set; }
        public ushort CategoryID {  get; set; }
        public clsCategory Category { get; private set; }
        public string UPC { get; set; }
        public string DefaultImagePath { get; set; }
        private string _OriginalImagePath { get; set; }
        public uint CreatedUserID { get; set; }
        public clsUser CreatedUser { get; private set; }
        
        public clsProduct() 
        {
            _Mode = enMode.AddNew;
        }

        private clsProduct(uint ProductID , string ProductName , ushort CategoryID , 
                string UPC , string ImagePath , uint CreatedUserID)
        {
            _Mode = enMode.Update;
            this.ProductID = ProductID;
            this.ProductName = ProductName;
            this.CategoryID = CategoryID;
            this.Category = clsCategory.Find(CategoryID);
            this.UPC = UPC;
            this.DefaultImagePath = ImagePath;
            this._OriginalImagePath = ImagePath;
            this.CreatedUserID = CreatedUserID;

        }

        static clsProduct()
        {
            clsProductData.OnErrorOccur += clsLogger.Log;
            clsLogger.SourceName = ConfigurationManager.AppSettings["SourceName"];
        }
        /// <summary>
        /// Find Product by id
        /// </summary>
        /// <param name="ProductID"></param>
        /// <returns>Return product object if found And null if not found</returns>
        static public clsProduct Find(uint ProductID)
        {
            string ProductName, UPC, ImagePath;
            ProductName = UPC = ImagePath = null;
            ushort? CategoryID = null;
            uint? CreatedUserID = null;
            if (clsProductData.Find(ProductID, ref ProductName, ref CategoryID, ref ImagePath,
                ref UPC, ref CreatedUserID))
            {
                return new clsProduct(ProductID, ProductName, CategoryID.Value, UPC, ImagePath, CreatedUserID.Value);
            }
            else return null;
        }
        /// <summary>
        /// Find Product by product name
        /// </summary>
        /// <param name="ProductName"></param>
        /// <returns>Return product object if found And null if not found</returns>
        static public clsProduct Find(string ProductName)
        {
            string  UPC, ImagePath;
             UPC = ImagePath = null;
            ushort? CategoryID = null;
            uint? CreatedUserID, ProductID;
            CreatedUserID = ProductID= null;
            if (clsProductData.Find(ProductName, ref ProductID, ref CategoryID, ref ImagePath,
                ref UPC, ref CreatedUserID))
            {
                return new clsProduct(ProductID.Value, ProductName, CategoryID.Value, UPC, ImagePath, CreatedUserID.Value);
            }
            else return null;
        }
        /// <summary>
        /// Find Product by product UPC
        /// </summary>
        /// <param name="UPC"></param>
        /// <returns>Return product object if found And null if not found</returns>
        static public clsProduct FindByUPC(string UPC)
        {
            string ProductName, ImagePath;
            ProductName  = ImagePath = null;
            ushort? CategoryID = null;
            uint? CreatedUserID, ProductID;
            CreatedUserID = ProductID = null;
            if (clsProductData.Find(UPC, ref ProductName,ref ProductID, ref CategoryID, ref ImagePath,
                 ref CreatedUserID))
            {
                return new clsProduct(ProductID.Value, ProductName, CategoryID.Value, UPC, ImagePath, CreatedUserID.Value);
            }
            else return null;
        }
        /// <summary>
        /// Check if the product name already used
        /// </summary>
        /// <param name="ProductName"></param>
        /// <returns>true If the name is used and false if not </returns>
        static public bool IsProductNameUsed(string ProductName)
        {
            return clsProductData.IsProductNameUsed(ProductName);
        }
        /// <summary>
        /// Check if the UPC already used
        /// </summary>
        /// <param name="UPC"></param>
        /// <returns>true If the UPC is used and false if not</returns>
        static public bool IsUPC_Used(string UPC)
        {
            return clsProductData.IsUPC_Used(UPC);
        }

        //bool _SetImagePath()
        //{
        //    if (DefaultImagePath != null)
        //    {
        //        Guid guid = Guid.NewGuid();
        //        string ImageExtension = Path.GetExtension(DefaultImagePath);
        //        string NewImagePath = "C:\\Inventory-Images\\" + guid.ToString()
        //            + ImageExtension;
        //        if (clsIO.CopyFileIntoFolder(DefaultImagePath, NewImagePath))
        //        {
        //            DefaultImagePath = NewImagePath;
        //            return true;
        //        }
        //        else return false;
        //    }
        //    return true;
        //}

        string GetNewImagePath(string OldImagePath)
        {
            string ImagesPath = ConfigurationManager.AppSettings["Images Path"].ToString();
            OldImagePath = clsIO.CopyImageIntoFolderWithNewUniqueName(OldImagePath, ImagesPath);
            return OldImagePath;
        }

        void _DeleteImage(string ImagePath)
        {
            Task.Run(() => clsIO.DeleteFileAfterTime(ImagePath));
        }

        bool _AddNew()
        {
            
            uint? ProductID = clsProductData.Insert(ProductName, CategoryID, DefaultImagePath, UPC
                , CreatedUserID);
            if (ProductID.HasValue)
            {
                this.ProductID = ProductID.Value;
                _OriginalImagePath = DefaultImagePath;
                return true;
            }
            else
            {
                _DeleteImage(DefaultImagePath);
                return false;
            }
        }

        bool _Update()
        {

            bool IsUpdated = clsProductData.Update(ProductID, ProductName, CategoryID, DefaultImagePath
                , UPC, CreatedUserID);

            if (DefaultImagePath != _OriginalImagePath)
            {
                if(IsUpdated)
                {
                    _DeleteImage(_OriginalImagePath);
                    _OriginalImagePath = DefaultImagePath;
                }
                else
                {
                    _DeleteImage(DefaultImagePath);
                    DefaultImagePath = _OriginalImagePath;
                }
            }
            return IsUpdated;
            
        }

        /// <summary>
        /// Save the current product into database 
        /// </summary>
        /// <returns>true if the product saved in the database and false if an error occured during save process</returns>
        public bool Save()
        {
            if (DefaultImagePath != _OriginalImagePath)
            {
                if ((DefaultImagePath = GetNewImagePath(DefaultImagePath))== null) return false;
            }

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
                default : return false;
            }
        }
        /// <summary>
        /// List Products
        /// </summary>
        /// <returns></returns>
        static public DataTable List()
        {
            return clsProductData.List();
        }
        /// <summary>
        /// List Products ID
        /// </summary>
        /// <returns>return all products id</returns>
        static public DataTable ListProductsID()
        {
            return clsProductData.ListProductsID();
        }
        /// <summary>
        /// List Products asynchronously
        /// </summary>
        /// <returns></returns>
        async static public Task<DataTable> ListAsync()
        {
            return await clsProductData.ListAsync();
        }

        /// <summary>
        /// List Products ID asynchronously
        /// </summary>
        /// <returns>return all products id</returns>
        async static public Task<DataTable> ListProductsIDAsync()
        {
            return await clsProductData.ListProductsIDAsync();
        }
        /// <summary>
        /// List Products By ID
        /// </summary>
        /// <param name="ProductName">Product Name</param>
        /// <param name="CategoryID"> Category ID And If Null It Will Get All Categories</param>
        /// <returns></returns>
        static public DataTable ListProductsID(string ProductName , ushort? CategoryID)
        {
            return clsProductData.ListProductsID(ProductName, (short?)CategoryID);
        }
        /// <summary>
        /// List Products By ID
        /// </summary>
        /// <param name="ProductName">Product Name</param>
        /// <param name="CategoryName">Category Name if null or not found it will get all categories</param>
        /// <returns></returns>
        static public DataTable ListProductsID(string ProductName , string CategoryName)
        {
            ushort? CategoryID = clsCategory.Find(CategoryName)?.CategoryID;
            return clsProductData.ListProductsID(ProductName, (short?)CategoryID);
        }

        /// <summary>
        /// Get list of products based on specific filters
        /// </summary>
        /// <param name="ProductName">Product Name</param>
        /// <param name="CategoryName">Category Name if null or not found it will get all categories</param>
        /// <returns></returns>
        static public HashSet<clsProduct> FilterProducts(string ProductName, string CategoryName)
        {
            ushort? CategoryID = clsCategory.Find(CategoryName)?.CategoryID;
            return clsProduct.FilterProducts(ProductName, (short?)CategoryID);
        }
        /// <summary>
        /// Get list of products based on specific filters
        /// </summary>
        /// <param name="ProductName">Product Name</param>
        /// <param name="CategoryID"> Category ID And If Null It Will Get All Categories</param>
        /// <returns></returns>
        static public HashSet<clsProduct> FilterProducts(string ProductName , short? CategoryID)
        {
            DataTable dtProducts = clsProductData.FilterProducts(ProductName, CategoryID);
            return _ConvertDataTableToList(dtProducts);
        }


        /// <summary>
        /// Get list of products asynchronously
        /// </summary>
        /// <returns></returns>
        static public async Task<HashSet<clsProduct>> ListProductsAsync()
        {
            DataTable dtProducts = await clsProductData.ListProductsAsync();
            return await Task.Run(() => { return _ConvertDataTableToList(dtProducts); });
        }




        
        static private HashSet<clsProduct> _ConvertDataTableToList(DataTable dtProducts)
        {
            object LockObject = new object();
            HashSet<clsProduct> liProducts = new HashSet<clsProduct>(dtProducts.Rows.Count);
            Parallel.For(0, dtProducts.Rows.Count, (i) =>
            {
                DataRow dr = dtProducts.Rows[i];
                uint ProductID = (uint)(long)dr["ID"];
                string ProductName = (string)dr["ProductName"];
                short CategoryID = (short)dr["CategoryID"];
                string DefaultImagePath = (string)dr["DefaultImagePath"];
                string UPC = (string)dr["UPC"];
                uint CreatedUserID = (uint)(long)dr["CreatedUserID"];
                clsProduct Product = new clsProduct(ProductID, ProductName, 
                    (ushort)CategoryID, UPC, DefaultImagePath, CreatedUserID);
                lock (LockObject)
                {
                    liProducts.Add(Product);
                }
            }
            ) ;
            return liProducts;
        }


        /// <summary>
        /// Delete product by id
        /// </summary>
        /// <param name="ProductID"></param>
        /// <returns>Return true if deleted successfully otherwise returns false</returns>
        static public bool DeleteProduct(uint ProductID)
        {
            if( clsProductData.Delete((int)ProductID , out string ImageLocation))
            {
                Task.Run(() => clsIO.DeleteFileAfterTime(ImageLocation));
                return true;
            }
            return false;
        }
        /// <summary>
        /// delete product by UPC
        /// </summary>
        /// <param name="UPC"></param>
        /// <returns>Return true if deleted successfully otherwise returns false</returns>
        static public bool DeleteProduct(string UPC)
        {
             if(clsProductData.Delete(UPC , out string ImageLocation))
            {
                Task.Run(() => clsIO.DeleteFileAfterTime(ImageLocation));
                return true;
            }
             return false;
        }


        /// <summary>
        /// get if product fit fill the filters or not
        /// </summary>
        /// <param name="ProductID"></param>
        /// <param name="ProductName"></param>
        /// <param name="CategoryID"></param>
        /// <returns></returns>
        static public bool IsValidProductFilter(uint ProductID, string ProductName, short? CategoryID)
        {
            return clsProductData.IsValidProductFilter(ProductID, ProductName, CategoryID);
        }
    }
}
