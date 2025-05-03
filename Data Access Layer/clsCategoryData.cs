using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    static public class clsCategoryData
    {

        static public event Action<Exception> OnErrorOccur;
        static public ushort? Insert(string CategoryName , string CategoryDescription)
        {
            ushort? CategoryID = null;
            try 
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Insert Into Categories
                                Values(@CategoryName , @CategoryDescription);
                                Select SCOPE_IDENTITY();";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryName", CategoryName);

                        if(string.IsNullOrEmpty(CategoryDescription))
                            Command.Parameters.AddWithValue("@CategoryDescription", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@CategoryDescription", CategoryDescription);
                        
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        if (Result != null && ushort.TryParse(Result.ToString(), out ushort Temp))
                        {
                            CategoryID = Temp;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return CategoryID;
        }

        static public bool Update(ushort CategoryID , string CategoryName, string CategoryDescription)
        {
            bool IsUpdated = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Update Categories
                                set CategoryName = @CategoryName
                                 , Description = @Description
                                    Where CategoryID = @CategoryID;";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryID", (short)CategoryID);
                        Command.Parameters.AddWithValue("@CategoryName", CategoryName);

                        if (string.IsNullOrEmpty(CategoryDescription))
                            Command.Parameters.AddWithValue("@Description", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@Description", CategoryDescription);
                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsUpdated = RowsAffected > 0;
                    }
                }
            }
            catch( Exception ex ) 
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsUpdated;
        }

        static public bool Delete(ushort CategoryID)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Delete From Categories
                                    Where CategoryID = @CategoryID;";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryID", (short)CategoryID);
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

        public static bool Delete(string CategoryName)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Delete From Categories
                                    Where CategoryName = @CategoryName;";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryName",CategoryName);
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

        static public bool Find(ushort CategoryID , ref string CategoryName 
            , ref string CategoryDescription)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Categories Where CategoryID = @CategoryID";
                    using(SqlCommand Command = new SqlCommand(Query,Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryID" , (short)CategoryID);
                        Connection.Open();
                        using(SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                CategoryName = (string)Reader["CategoryName"];
                                CategoryDescription = (Reader["Description"] == DBNull.Value)?
                                    null : (string)Reader["Description"];
                            }
                        }
                    }
                }
            }catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsFound;
        }

        static public bool Find( string CategoryName , ref ushort CategoryID
            , ref string CategoryDescription)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Categories Where CategoryName = @CategoryName";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryName", CategoryName);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                CategoryID = (ushort)(short)Reader["CategoryID"];
                                CategoryDescription = (Reader["Description"] == DBNull.Value) ?
                                    null : (string)Reader["Description"];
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
            DataTable dtCategories = new DataTable();
            try
            {
                
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select CategoryID as [Category ID] 
                                 , CategoryName as [Category] From Categories";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                dtCategories.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex){ OnErrorOccur?.Invoke(ex); }
            return dtCategories;
        }

        async static public Task<DataTable> ListAsync()
        {
            DataTable dtCategories = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string Query = @"Select CategoryID as [Category ID] 
                                 , CategoryName as [Category] From Categories";
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        if (Reader.HasRows)
                        {
                            dtCategories.Load(Reader);
                        }
                    }
                }
            }
            return dtCategories;
        }
    }

}

