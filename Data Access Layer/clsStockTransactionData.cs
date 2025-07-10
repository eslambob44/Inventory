using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    static public class clsStockTransactionData
    {
        static public event Action<Exception> OnErrorOccur;

        static public uint? AddNewTransaction(uint Supplier_sProductID , int Quantity , 
            uint CreatedUserID)
        {
            uint? TransactionID = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using(SqlCommand Command = new SqlCommand("SP_AddNewStockTransaction" , Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductID" , (long)Supplier_sProductID );
                        Command.Parameters.AddWithValue("@Quantity" , Quantity );
                        Command.Parameters.AddWithValue("@CreatedUserID" , (long)CreatedUserID);
                        Connection.Open();
                        object result  = Command.ExecuteScalar(); 
                        if( result != null && uint.TryParse(result.ToString() , out uint temp) )
                        {
                            TransactionID = temp;
                        }
                    }
                }
            }
            catch(Exception e)
            {
                OnErrorOccur?.Invoke(e);
            }
            return TransactionID;
        }

        static public bool DeleteTransaction(uint TransactionID)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteStockTransaction", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ID", (long)TransactionID);
                        Connection.Open();
                        IsDeleted = Command.ExecuteNonQuery()>0;
                    }
                }
            }
            catch (Exception e)
            {
                OnErrorOccur?.Invoke(e);
            }
            return IsDeleted;
        }

        static public DataTable ListStockTransactions(uint TransactionID)
        {
            DataTable dtTransactions = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_ListStockTransactions", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@Supplier_sProductID", (long)TransactionID);
                        Connection.Open();
                        using(SqlDataReader reader = Command.ExecuteReader())
                        {
                            if(reader.HasRows)
                            {
                                dtTransactions.Load(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                OnErrorOccur?.Invoke(e);
            }
            return dtTransactions;
        }

        async static public Task<DataTable> ListStockTransactionsAsync(uint TransactionID)
        {
            DataTable dtTransactions = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_ListStockTransactions", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@Supplier_sProductID", (long)TransactionID);
                        Connection.Open();
                        using (SqlDataReader reader = await Command.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                dtTransactions.Load(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                OnErrorOccur?.Invoke(e);
            }
            return dtTransactions;
        }

        static public bool IsStockTransactionChangedStockLevel(uint TransactionID , out bool IsLowStockLevel)
        {
            bool IsChanged = false;
            IsLowStockLevel = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsThisTransactionChangedStockLevel", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@TransactionID", (long)TransactionID);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        if (Result != null && bool.TryParse(Result.ToString(), out bool Temp))
                        {
                            IsChanged = true;
                            IsLowStockLevel = Temp;
                        }
                    }
                }
            }
            catch(Exception e)
            {
                OnErrorOccur?.Invoke(e);
            }
            return IsChanged;
        }

    }
}
