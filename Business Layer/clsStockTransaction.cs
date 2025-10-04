using Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
    public class clsStockTransaction
    {
        enum enMode { AddNew , ReadOnly}
        enMode Mode;
        public uint? TransactionID { get;private set; }
        public uint? Supplier_sProductID { get; set; }
        public int? Quantity { get; set; }
        public DateTime? Date { get; private set; }
        public uint? CreatedUserID { get;  set; }

        public  class TransactionEventArgs : EventArgs
        {
            public enum enStockLevel { LowStockLevel , HighStockLevel }
            public enStockLevel StockLevel { get; }
            public TransactionEventArgs(enStockLevel StockLevel)
            {
                this.StockLevel = StockLevel;
            }

            public TransactionEventArgs(bool IsLowStockLevel)
            {
                this.StockLevel = (IsLowStockLevel)?enStockLevel.LowStockLevel:
                    enStockLevel.HighStockLevel;
            }
        
        }

        private event EventHandler<TransactionEventArgs> onChangedStockLevel;

        public void Subscribe(EventHandler<TransactionEventArgs> Func)
        {
            onChangedStockLevel += Func;
        }

        public void Unsubscribe(EventHandler<TransactionEventArgs> Func)
        {
            onChangedStockLevel -= Func;
        }

        internal clsStockTransaction()
        {
            Mode = enMode.AddNew;
            TransactionID = null;
            Supplier_sProductID = null;
            Quantity = null;
            Date = DateTime.Now;
            CreatedUserID = null;
        }

        static clsStockTransaction()
        {
            clsStockTransactionData.OnErrorOccur += clsLogger.Log;
        }

        bool _AddNew()
        {
            uint? ID = clsStockTransactionData.AddNewTransaction(Supplier_sProductID.Value, Quantity.Value, CreatedUserID.Value);
            if(ID != null )
            {
                this.TransactionID = ID;
                _HandleIfTransactionChangeTheStockLevel();
                return true;
            }
            return false;
        }


        void _HandleIfTransactionChangeTheStockLevel()
        {
            if(clsStockTransactionData.IsStockTransactionChangedStockLevel(this.TransactionID.Value , out bool IsLowStock))
            {
                onChangedStockLevel?.Invoke(this , new TransactionEventArgs(IsLowStock));
            }
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.ReadOnly;
                        return true;
                    }else return false;
                default: return false;
            }
        }

        static public bool Delete(uint TransactionID)
        {
            return clsStockTransactionData.Delete(TransactionID);
        }

        static internal DataTable ListTransactions(uint Supplier_sProductID)
        {
            return clsStockTransactionData.ListStockTransactions(Supplier_sProductID);
        }

        async static internal Task<DataTable> ListTransactionsAsync(uint Supplier_sProductID)
        {
            return await clsStockTransactionData.ListStockTransactionsAsync(Supplier_sProductID);
        }

    }
}
