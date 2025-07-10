using Data_Access_Layer;
using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace Business_Layer
{
    public class clsSupplierProducts
    {
        enum enMode { AddNew , Update}
        enMode _Mode;
        public uint? ID { get; private set; }
        public uint? SupplierID { get; set; }

        public clsSupplier Supplier { get;private set; }
        public uint? ProductID { get; set; }
        public clsProduct Product { get; private set; }
        public float? UnitPrice { get;set; }
        public uint? InitialStockQuantity { get; set; }
        public uint? CreatedUserID { get; set; }
        public clsUser CreatedUser { get; private set; }
        public string SKU { get; private set; }
        public string ImagePath { get;set;}
        
        public short? LowStockThreshold { get; set; }

        /// <summary>
        /// This field is automatically set
        /// </summary>
        public DateTime InitialDate { get; private set; }

        /// <summary>
        /// this property gets its value from data base directly so be careful when you use it
        /// </summary>
        public int NumberOfProducts
        {
            get
            {
                return clsSupplierProductsData.GetNumberOfProduct((int)ID.Value);
            }
        }

        public enum enStockLevel { LowStockLevel , HighStockLevel}
        public enStockLevel? StockLevel
        {
            get
            {
                bool? IsLowStockLevel = IsProductHasLowStockLevel();
                if(IsLowStockLevel.HasValue)
                {
                    if(IsLowStockLevel.Value) return enStockLevel.LowStockLevel;
                    else return enStockLevel.HighStockLevel;
                }
                return null;
            }
        }

        static clsSupplierProducts()
        {
            clsSupplierProductsData.OnErrorOccur += clsLogger.Log;
            clsLogger.SourceName = ConfigurationManager.AppSettings["SourceName"].ToString();
        }
        /// <summary>
        /// Get new object ready to inserted
        /// </summary>
        public clsSupplierProducts()
        {
            _Mode = enMode.AddNew;
            SupplierID = null;
            ProductID = null;
            UnitPrice = null;
            InitialStockQuantity = null;
            CreatedUserID = null;
            SKU = null;
            ImagePath = null;
            LowStockThreshold = null;
            InitialDate = DateTime.Now;
        }

         clsSupplierProducts( uint iD, uint supplierID, uint productID, float unitPrice, uint initialStockQuantity, uint createdUserID, string sKU, string imagePath, short lowStockThreshold, DateTime initialDate)
        {
            _Mode = enMode.Update;
            ID = iD;
            SupplierID = supplierID;
            Supplier = clsSupplier.Find(SupplierID.Value);
            ProductID = productID;
            Product = clsProduct.Find(ProductID.Value);
            UnitPrice = unitPrice;
            InitialStockQuantity = initialStockQuantity;
            CreatedUserID = createdUserID;
            CreatedUser = clsUser.Find(CreatedUserID.Value);
            SKU = sKU;
            ImagePath = imagePath;
            LowStockThreshold = lowStockThreshold;
            InitialDate = initialDate;
        }


        /// <summary>
        /// Find By ID 
        /// </summary>
        /// <param name="ID"></param>
        /// <returns>an object full with data and null if not found</returns>
        static public clsSupplierProducts Find(uint ID)
        {
            uint? SupplierID, ProductID, CreatedUserID, InitialStockQuantity;
            SupplierID = ProductID = CreatedUserID = InitialStockQuantity = null;

            float? UnitPrice = null;
            short? LowStockThreshold = null;
            DateTime? InitialDate = null;
            string SKU, ImagePath;
            SKU = ImagePath = null;

            if (clsSupplierProductsData.Find(ID, ref UnitPrice, ref InitialStockQuantity,
                    ref CreatedUserID, ref SKU, ref ImagePath, ref SupplierID,
                    ref ProductID, ref LowStockThreshold, ref InitialDate))
            {
                return new clsSupplierProducts(ID, SupplierID.Value, ProductID.Value, UnitPrice.Value,
                    InitialStockQuantity.Value, CreatedUserID.Value, SKU, ImagePath, LowStockThreshold.Value
                    , InitialDate.Value);
            }
            else return null;
        }
        /// <summary>
        /// Find By Supplier ID and Product ID
        /// </summary>
        /// <param name="SupplierID"></param>
        /// <param name="ProductID"></param>
        /// <returns>an object full with data and null if not found</returns>
        static public clsSupplierProducts Find(uint SupplierID, uint ProductID)
        {
            uint? ID, CreatedUserID, InitialStockQuantity;
            ID = CreatedUserID = InitialStockQuantity = null;

            float? UnitPrice = null;
            short? LowStockThreshold = null;
            DateTime? InitialDate = null;
            string SKU, ImagePath;
            SKU = ImagePath = null;

            if (clsSupplierProductsData.Find(SupplierID,ProductID,ref ID , ref UnitPrice,
                ref InitialStockQuantity, ref CreatedUserID,ref SKU , ref ImagePath , 
                ref LowStockThreshold , ref InitialDate))
            {
                return new clsSupplierProducts(ID.Value, SupplierID, ProductID, UnitPrice.Value,
                    InitialStockQuantity.Value, CreatedUserID.Value, SKU, ImagePath, LowStockThreshold.Value
                    , InitialDate.Value);
            }
            else return null;
        }


        /// <summary>
        /// Find By SKU
        /// </summary>
        /// <param name="SKU"></param>
        /// <returns>an object full with data and null if not found</returns>
        static public clsSupplierProducts Find(string SKU)
        {
            uint? ID, CreatedUserID, InitialStockQuantity , SupplierID , ProductID;
            ID = CreatedUserID = InitialStockQuantity = SupplierID = ProductID= null;

            float? UnitPrice = null;
            short? LowStockThreshold = null;
            DateTime? InitialDate = null;
            string  ImagePath;
             ImagePath = null;

            if (clsSupplierProductsData.Find(SKU , ref ID, ref UnitPrice, ref InitialStockQuantity,
                    ref CreatedUserID, ref ImagePath, ref SupplierID,
                    ref ProductID, ref LowStockThreshold, ref InitialDate))
            {
                return new clsSupplierProducts(ID.Value, SupplierID.Value, ProductID.Value, UnitPrice.Value,
                    InitialStockQuantity.Value, CreatedUserID.Value, SKU, ImagePath, LowStockThreshold.Value
                    , InitialDate.Value);
            }
            else return null;
        }

        /// <summary>
        /// Delete the record from database and the image from the folder
        /// </summary>
        /// <param name="ID"></param>
        /// <returns>True if the deletion process succeeded and false if not</returns>
        static public bool Delete(uint ID)
        {
            if(clsSupplierProductsData.Delete(ID ,out string ImagePath))
            {
                clsIO.DeleteFile(ImagePath);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Delete the record from database and the image from the folder
        /// </summary>
        /// <param name="ID"></param>
        /// <returns>True if the deletion process succeeded and false if not</returns>
        static public bool Delete(uint SupplierID , uint ProductID)
        {
            if(clsSupplierProductsData.Delete(ProductID,SupplierID,out  string ImagePath))
            {
                clsIO.DeleteFile(ImagePath);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Delete the record from database and the image from the folder
        /// </summary>
        /// <param name="ID"></param>
        /// <returns>True if the deletion process succeeded and false if not</returns>
        static public bool Delete(string SKU)
        {
            if(clsSupplierProductsData.Delete(SKU ,out string ImagePath))
            {
                clsIO.DeleteFile(ImagePath);
                return true;
            }
            return false;
        }
        
        string _CopyImageToNewFolder(string ImagePath)
        {
            string FolderPath = ConfigurationManager.AppSettings["Images Path"].ToString();
            return clsIO.CopyImageIntoFolderWithNewUniqueName(ImagePath,FolderPath);

        }

        string _GenerateSKU_Part(string Part)
        {


            List<string> liWords = clsMyString.GetWords(Part);
            if (liWords.Count == 0) return null;


            if (liWords.Count == 1  )
            {
                if(liWords[0].Length >= 3)
                    return liWords[0].Substring(0, 3);
                else return liWords[0];
            }
            if(liWords.Count == 2)
            {
                return liWords[0].Substring(0,1) + liWords[1].Substring(0,2);
            }
            else
            {
                return liWords[0].Substring(0, 1) + liWords[1].Substring(0, 1)
                    + liWords[2].Substring(0, 1);
            }
        }


        // sku is generally not fully random and use things like category and product 
        // to generate the SKU
         string _GenerateSKU()
        {
            clsProduct Product = clsProduct.Find(ProductID.Value);
            string ProductName = Product.ProductName;
            string Category = Product.Category.Name;
            string SupplierName = clsSupplier.Find(SupplierID.Value).SupplierName;

            StringBuilder SKU = new StringBuilder("");
            SKU.Append(_GenerateSKU_Part(Category) + "-");
            SKU.Append(_GenerateSKU_Part(ProductName)+"-");
            SKU.Append(_GenerateSKU_Part(SupplierName)+ "-");
            bool IsSKU_UsedBefore ;
            do
            {
                Random rnd = new Random();
                SKU.Append(rnd.Next(100, 999).ToString());
                IsSKU_UsedBefore = (IsSKU_Used(SKU.ToString()));
                if (IsSKU_UsedBefore)
                {
                    SKU.Remove(12, 3);
                }
            }while (IsSKU_UsedBefore);
            return SKU.ToString();

        }

        bool _AddNew()
        {
            SKU = _GenerateSKU();
            if(ImagePath != null)
                ImagePath = _CopyImageToNewFolder (ImagePath);
            uint? ID = clsSupplierProductsData.Insert(SupplierID.Value, UnitPrice.Value
                , (int)InitialStockQuantity.Value, CreatedUserID.Value
                , SKU, ImagePath, ProductID.Value, LowStockThreshold.Value);
            if(ID != null)
            {
                this.ID = ID.Value;
                return true;
            }
            else
            {
                clsIO.DeleteFile (ImagePath);
                return false;
            }
                

        }

        bool _Update()
        {
            if(ImagePath != null && ImagePath != Product.DefaultImagePath)
            {
                ImagePath = _CopyImageToNewFolder (ImagePath);
            }

            if(clsSupplierProductsData.Update(ID.Value , SupplierID.Value , UnitPrice.Value,
                (int)InitialStockQuantity.Value,ImagePath , ProductID.Value , LowStockThreshold.Value))
            {
                return true;
            }
            else
            {
                clsIO.DeleteFile(ImagePath);
                return false;
            }
        }

        /// <summary>
        /// save the current record
        /// </summary>
        /// <returns>True if saved successfully other wise false</returns>
         public bool Save()
        {
            switch (_Mode)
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

        /// <summary>
        /// list all records
        /// </summary>
        /// <returns></returns>
        static public DataTable List()
        {
            return clsSupplierProductsData.List();
        }

        /// <summary>
        /// list all records asynchronously
        /// </summary>
        /// <returns></returns>
        static async public Task<DataTable> ListAsync()
        {
            return await clsSupplierProductsData.ListAsync();
        }

        /// <summary>
        /// check if SKU used before
        /// </summary>
        /// <param name="SKU"></param>
        /// <returns>true if it's used before otherwise false</returns>
        static public bool IsSKU_Used(string SKU)
        {
            return clsSupplierProductsData.IsSKU_Used(SKU);
        }

        /// <summary>
        /// Check if the supplier has already store this product in the inventory
        /// </summary>
        /// <param name="SupplierID"></param>
        /// <param name="ProductID"></param>
        /// <returns>true if the supplier has this product in the inventory otherwise false</returns>
        static public bool IsSupplierHasAlreadyThisProduct(uint SupplierID , uint ProductID)
        {
            return clsSupplierProductsData.IsSupplierHasAlreadyThisProduct(SupplierID 
                    , ProductID);
        }


        public bool AddOrRemoveFromStock(int Quantity , uint CreatedUserID)
        {
            clsStockTransaction transaction = new clsStockTransaction();
            transaction.Supplier_sProductID = ID;
            transaction.Quantity = Quantity;
            transaction.CreatedUserID = CreatedUserID;
            transaction.Subscribe(_HandleTransactionChangeStockLevel);
            return transaction.Save();
        }

        public class TransactionEventArgs
        {
            public clsStockTransaction transaction;
            public clsStockTransaction.TransactionEventArgs.enStockLevel StockLevel;
            public TransactionEventArgs(clsStockTransaction transaction, clsStockTransaction.TransactionEventArgs.enStockLevel stockLevel)
            {
                this.transaction = transaction;
                StockLevel = stockLevel;
            }
        }

        private event EventHandler<TransactionEventArgs> onStockLevelChanged;

        public void Subscribe(EventHandler<TransactionEventArgs> Func)
        { onStockLevelChanged += Func; }
        public void Unsubscribe(EventHandler<TransactionEventArgs> Func)
        {
            onStockLevelChanged -= Func;
        }

        void _HandleTransactionChangeStockLevel(object sender, clsStockTransaction.TransactionEventArgs e)
        {
            onStockLevelChanged?.Invoke(this , new TransactionEventArgs(sender as clsStockTransaction , e.StockLevel));
        }

        public DataTable ListTransactions()
        {
            return clsStockTransaction.ListTransactions(ID.Value);
        }

        async public Task<DataTable> ListTransactionsAsync()
        {
            return await clsStockTransaction.ListTransactionsAsync(ID.Value);
        }

        static public DataTable ListTransactions(uint Supplier_sProductID)
        {
            return clsStockTransaction.ListTransactions(Supplier_sProductID);
        }

        static async public Task<DataTable> ListTransactionsAsync(uint Supplier_sProductID)
        {
            return await clsStockTransaction.ListTransactionsAsync(Supplier_sProductID);
        }

        bool? IsProductHasLowStockLevel()
        {
            return clsSupplierProductsData.IsProductHasLowStockLevel(ID.Value);
        }

    }
}
