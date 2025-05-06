using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    static public class clsSupplierData
    {
        static public event Action<Exception> OnErrorOccur;
        static public uint? Insert(string SupplierName , string Email , uint CreatedUserID)
        {
            uint? SupplierID = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Insert Into Suppliers 
                                Values(@SupplierName , @CreatedUserID , @Email);
                                Select SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(Query, Connection))
                    {
                        command.Parameters.AddWithValue("@SupplierName", SupplierName);
                        command.Parameters.AddWithValue("@CreatedUserID", (long)CreatedUserID);
                        if (string.IsNullOrEmpty(Email))
                            command.Parameters.AddWithValue("@Email", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@Email", Email);
                        Connection.Open();
                        object Result = command.ExecuteScalar();
                        if (Result != null && uint.TryParse(Result.ToString(), out uint Temp))
                        {
                            SupplierID = Temp;
                        }
                    }
                }
            } 
            catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return SupplierID;
        }
        static public bool Update(uint SupplierID,string SupplierName, string Email)
        {
            bool IsUpdated = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Update Suppliers
                                    Set SupplierName = @SupplierName,
                                        Email = @Email
                                        Where SupplierID = @SupplierID";
                    using(SqlCommand Command =  new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        Command.Parameters.AddWithValue("@SupplierName" , SupplierName);
                        if (string.IsNullOrEmpty(Email))
                            Command.Parameters.AddWithValue("@Email", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@Email", Email);
                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsUpdated = RowsAffected> 0;    
                    }
                }
            }catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsUpdated;
        }
        static public bool Delete(uint SupplierID) 
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Delete From Suppliers Where SupplierID = @SupplierID;";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        
                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsDeleted = RowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsDeleted;
        }
        static public bool Find(uint SupplierID , ref string SupplierName , ref string Email
            , ref uint? CreatedUserID)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Suppliers 
                                    Where SupplierID = @SupplierID";
                    using(SqlCommand command = new SqlCommand(Query , Connection))
                    {
                        command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        Connection.Open();
                        using(SqlDataReader Reader = command.ExecuteReader())
                        {
                            if(Reader.Read())
                            {
                                IsFound = true;
                                SupplierName = (string)Reader["SupplierName"];
                                Email = (Reader["Email"] != DBNull.Value) ?
                                    (string)Reader["Email"] : null;
                                CreatedUserID = (uint)(long)Reader["CreatedUserID"];
                            }
                        }
                    }
                } 
            }
            catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsFound;
        }
        static public bool Find(string SupplierName,ref uint? SupplierID , ref string Email
            , ref uint? CreatedUserID)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Suppliers 
                                    Where SupplierName = @SupplierName";
                    using (SqlCommand command = new SqlCommand(Query, Connection))
                    {
                        command.Parameters.AddWithValue("@SupplierName", SupplierName);
                        Connection.Open();
                        using (SqlDataReader Reader = command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                SupplierID = (uint)(long)Reader["SupplierID"];
                                Email = (Reader["Email"] != DBNull.Value) ?
                                    (string)Reader["Email"] : null;
                                CreatedUserID = (uint)(long)Reader["CreatedUserID"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsFound;
        }

        static public DataTable List()
        {
            DataTable dtSuppliers = new DataTable();
            try
            {

                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select SupplierID as [Supplier ID] 
                                    , SupplierName as [Supplier Name] ,Email 
                                    , [Number of Products] = 
                                    (Select Count(*) From [Suppliere'sProducts] 
                                    Where SupplierID = Suppliers.SupplierID)
                                    From Suppliers;";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                dtSuppliers.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { OnErrorOccur?.Invoke(ex); }
            return dtSuppliers;
        }

        async static public Task<DataTable> ListAsync()
        {
            DataTable dtSuppliers = new DataTable();
            try
            {

                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select SupplierID as [Supplier ID] 
                                    , SupplierName as [Supplier Name] ,Email 
                                    , [Number of Products] = 
                                    (Select Count(*) From [Suppliere'sProducts] 
                                    Where SupplierID = Suppliers.SupplierID)
                                    From Suppliers;";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dtSuppliers.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { OnErrorOccur?.Invoke(ex); }
            return dtSuppliers;
        }

        static public bool IsUsedEmail(string Email)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select 1 From Suppliers 
                                    Where Email = @Email";
                    using (SqlCommand command = new SqlCommand(Query, Connection))
                    {
                        command.Parameters.AddWithValue("@Email", Email);
                        Connection.Open();
                        object Result = command.ExecuteScalar();
                        IsFound = Result != null;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsFound;
        }

        static public bool IsSupplierExists(string SupplierName)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select 1 From Suppliers 
                                    Where SupplierName = @SupplierName";
                    using (SqlCommand command = new SqlCommand(Query, Connection))
                    {
                        command.Parameters.AddWithValue("@SupplierName", SupplierName);
                        Connection.Open();
                        object Result = command.ExecuteScalar();
                        IsFound = Result != null;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsFound;
        }

    }
}
