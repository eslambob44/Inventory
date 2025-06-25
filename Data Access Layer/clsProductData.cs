using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    static public class clsProductData
    {
        static public event Action<Exception> OnErrorOccur;
        static public uint? Insert(string ProductName , ushort CategoryID , string DefaultImagePath
            , string UPC , uint CreatedUserID)
        {
            uint? ProductID = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"INSERT INTO [dbo].[Products]
                                       ([ProductName],[CategoryID],[DefaultImagePath],[UPC],
                                        [CreatedUserID])
                                 VALUES
                                       (@ProductName,@CategoryID,@DefaultImagePath,@UPC,
                                        @CreatedUserID);
                                 Select SCOPE_IDENTITY();";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ProductName", ProductName);
                        Command.Parameters.AddWithValue("@CategoryID", (short)CategoryID);
                        Command.Parameters.AddWithValue("@DefaultImagePath", DefaultImagePath);
                        Command.Parameters.AddWithValue("@UPC", UPC);
                        Command.Parameters.AddWithValue("@CreatedUserID" , (long)CreatedUserID);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        if (Result != null && uint.TryParse(Result.ToString(), out uint Temp))
                        {
                            ProductID = Temp;
                        }
                    }
                }
            } 
            catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return ProductID;
        }

        static public bool Update(uint ProductID , string ProductName, ushort CategoryID
            , string DefaultImagePath, string UPC , uint CreatedUserID)
        {
            bool IsUpdated = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"UPDATE [dbo].[Products]
                                          SET [ProductName] = @ProductName
                                             ,[CategoryID] = @CategoryID
                                             ,[DefaultImagePath] = @DefaultImagePath
                                             ,[UPC] = @UPC
                                             ,[CreatedUserID] = @CreatedUserID
                                        WHERE ID = @ProductID";
                    using(SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ProductID" , (long)ProductID);
                        Command.Parameters.AddWithValue("@ProductName", ProductName);
                        Command.Parameters.AddWithValue("@CategoryID", (short)CategoryID);
                        Command.Parameters.AddWithValue("@DefaultImagePath", DefaultImagePath);
                        Command.Parameters.AddWithValue("@UPC", UPC);
                        Command.Parameters.AddWithValue("@CreatedUserID", (long)CreatedUserID);
                        Connection.Open();
                        IsUpdated = Command.ExecuteNonQuery()>0;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsUpdated;
        }

        static public bool Delete(int ProductID , out string ImageLocation)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteProduct", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductID", (long)ProductID);
                        SqlParameter outParam = new SqlParameter("@ProductImagePath", SqlDbType.NVarChar,255) ;
                        outParam.Direction=ParameterDirection.Output;
                        Command.Parameters.Add(outParam);
                        SqlParameter returnParam = new SqlParameter("@ReturnValue" , SqlDbType.Int);
                        returnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(returnParam);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        IsDeleted = (int)returnParam.Value > 0;
                        ImageLocation = Command.Parameters["@ProductImagePath"].Value.ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
                ImageLocation = null;
            }
            return IsDeleted;
        }

        static public bool Delete(string UPC ,out string ImageLocation)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteProductUsingUPC", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure ;
                        Command.Parameters.AddWithValue("@UPC", UPC);
                        SqlParameter outParam = new SqlParameter("@ProductImagePath", SqlDbType.NVarChar,255);
                        outParam.Direction = ParameterDirection.Output;
                        Command.Parameters.Add(outParam);
                        SqlParameter returnParam = new SqlParameter("@ReturnValue", SqlDbType.Int);
                        returnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(returnParam);
                        Connection.Open();
                        Command.ExecuteNonQuery ();
                        IsDeleted = (int)returnParam.Value > 0;
                        ImageLocation = Command.Parameters["@ProductImagePath"].Value.ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
                ImageLocation = null;
            }
            return IsDeleted;
        }

        static public bool Find(uint ProductID , ref string ProductName , ref ushort? CategoryID ,
            ref string DefaultImagePath , ref string UPC , ref uint? CreatedUserID)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Products
                                    Where ID = @ProductID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ProductID", (long)ProductID);
                        Connection.Open();
                        using(SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if(Reader.Read())
                            {
                                IsFound = true;
                                ProductName = (string)Reader["ProductName"];
                                CategoryID = (ushort)(short)Reader["CategoryID"];
                                DefaultImagePath = (string)Reader["DefaultImagePath"];
                                UPC = (string)Reader["UPC"];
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

        static public bool Find(string ProductName, ref uint? ProductID  , ref ushort? CategoryID,
            ref string DefaultImagePath, ref string UPC , ref uint? CreatedUserID)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Products
                                    Where ProductName = @ProductName";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ProductName", ProductName);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                ProductID = (uint)(long)Reader["ID"];
                                CategoryID = (ushort)(short)Reader["CategoryID"];
                                DefaultImagePath = (string)Reader["DefaultImagePath"];
                                UPC = (string)Reader["UPC"];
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

        static public bool Find(string UPC,ref string ProductName, ref uint? ProductID, ref ushort? CategoryID,
            ref string DefaultImagePath , ref uint? CreatedUserID  )
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Products
                                    Where UPC = @UPC";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UPC", UPC);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                ProductID = (uint)(long)Reader["ID"];
                                CategoryID = (ushort)(short)Reader["CategoryID"];
                                DefaultImagePath = (string)Reader["DefaultImagePath"];
                                ProductName = (string)Reader["ProductName"];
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

        static public bool IsProductNameUsed(string ProductName)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select 1 From Products
                                    Where ProductName = @ProductName";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ProductName",ProductName);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        IsFound = (Result != null);
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsFound;
        }

        static public bool IsUPC_Used(string UPC)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select 1 From Products
                                    Where UPC = @UPC";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UPC", UPC);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        IsFound = (Result != null);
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
            DataTable dtProducts = new DataTable();
            try
            {
                using(SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select ID , ProductName as [Product Name] 
                                    , CategoryName as [Category Name] , UPC From Products
                                    inner join Categories 
                                    on Categories.CategoryID = Products.CategoryID
                                    Order By ProductName";
                    using (SqlCommand Command = new SqlCommand(Query,Connection))
                    {
                        Connection.Open();
                        using(SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if(Reader.HasRows)
                            {
                                dtProducts.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }

        async static public Task<DataTable> ListAsync()
        {
            DataTable dtProducts = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select ID , ProductName as [Product Name] 
                                    , CategoryName as [Category Name] , UPC From Products
                                    inner join Categories 
                                    on Categories.CategoryID = Products.CategoryID
                                    Order By ProductName";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dtProducts.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }

        async static public Task<DataTable>ListProductsAsync()
        {
            DataTable dtProducts = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Products";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dtProducts.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }

        static public DataTable ListProductsID()
        {
            DataTable dtProducts = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select ID From Products Order By ProductName";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                dtProducts.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }

        static public DataTable ListProductsID(string ProductName , short? CategoryID)
        {
            DataTable dtProducts = new DataTable();
            try
            {
                using(SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using(SqlCommand  Command = new SqlCommand("SP_ListProductsByNameAndCategory" , Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductName", ProductName);
                        if (CategoryID != null)
                            Command.Parameters.AddWithValue("@CategoryID", CategoryID);
                        else
                            Command.Parameters.AddWithValue("@CategoryID", DBNull.Value);
                        Connection.Open();
                        using(SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if(Reader.HasRows)
                            {
                                dtProducts.Load(Reader) ;
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }

        async static public Task<DataTable> ListProductsIDAsync()
        {
            DataTable dtProducts = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select ID From Products Order By ProductName";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dtProducts.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }

        static public DataTable FilterProducts(string ProductName, short? CategoryID)
        {
            DataTable dtProducts = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_ListAllProductsByNameAndCategory", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductName", ProductName);
                        if (CategoryID != null)
                            Command.Parameters.AddWithValue("@CategoryID", CategoryID);
                        else
                            Command.Parameters.AddWithValue("@CategoryID", DBNull.Value);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                dtProducts.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }


        async static public Task<DataTable> FilterProductsAsync(string ProductName, short? CategoryID)
        {
            DataTable dtProducts = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_ListAllProductsByNameAndCategory", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductName", ProductName);
                        if (CategoryID != null)
                            Command.Parameters.AddWithValue("@CategoryID", CategoryID);
                        else
                            Command.Parameters.AddWithValue("@CategoryID", DBNull.Value);
                        Connection.Open();
                        using (SqlDataReader Reader =await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dtProducts.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dtProducts;
        }

        static public bool IsValidProductFilter(uint ProductID , string ProductName, short? CategoryID)
        {
            bool IsValid = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsProductMeetTheFilter", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductName", ProductName);
                        if (CategoryID != null)
                            Command.Parameters.AddWithValue("@CategoryID", CategoryID);
                        else
                            Command.Parameters.AddWithValue("@CategoryID", DBNull.Value);
                        Command.Parameters.AddWithValue("@ProductID" , (long)ProductID);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        IsValid = (Result != null && int.TryParse(Result.ToString(), out int Temp));
                            
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsValid;
        }

    }
}
