using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Data_Access_Layer
{
    static public class clsSupplierProductsData
    {
        static public event Action<Exception> OnErrorOccur;

        static public uint? Insert(uint SupplierID, float UnitPrice
            , int InitialStockQuantity, uint CreatedUserID, string SKU, string ImagePath,
            uint ProductID, short LowStockThreshold)
        {
            uint? ID = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_InsertSupplier'sProduct", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        Command.Parameters.AddWithValue("@UnitPrice", (decimal)UnitPrice);
                        Command.Parameters.AddWithValue("@InitialStockQuantity", InitialStockQuantity);
                        Command.Parameters.AddWithValue("@CreatedUserID", (long)CreatedUserID);
                        Command.Parameters.AddWithValue("@SKU", SKU);
                        if (string.IsNullOrEmpty(ImagePath))
                            Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@ImagePath", ImagePath);
                        Command.Parameters.AddWithValue("@ProductID", (long)ProductID);
                        Command.Parameters.AddWithValue("@LowStockThreshold", LowStockThreshold);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        if (Result != null && uint.TryParse(Result.ToString(), out uint Temp))
                        {
                            ID = Temp;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return ID;
        }

        static public bool Update(uint ID, uint SupplierID, float UnitPrice
            , int InitialStockQuantity, string ImagePath,
            uint ProductID, short LowStockThreshold)
        {
            bool IsUpdated = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdateSupplier'sProduct", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ID", (long)ID);
                        Command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        Command.Parameters.AddWithValue("@UnitPrice", (decimal)UnitPrice);
                        Command.Parameters.AddWithValue("@InitialStockQuantity", (int)InitialStockQuantity);
                        if (string.IsNullOrEmpty(ImagePath))
                            Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@ImagePath", ImagePath);
                        Command.Parameters.AddWithValue("@ProductID", (long)ProductID);
                        Command.Parameters.AddWithValue("@LowStockThreshold", LowStockThreshold);
                        Connection.Open();
                        IsUpdated = Command.ExecuteNonQuery() > 0;

                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }

            return IsUpdated;

        }

        static public bool Delete(uint ID, out string ImagePath)
        {
            bool IsDeleted = false;
            ImagePath = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteSupplier'sProduct", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        SqlParameter ImagePathOutputParam = new SqlParameter("@ImagePath",
                            SqlDbType.NVarChar, 255);
                        ImagePathOutputParam.Direction = ParameterDirection.Output;
                        Command.Parameters.Add(ImagePathOutputParam);
                        SqlParameter ReturnParam = new SqlParameter("@OutPut", SqlDbType.Int);
                        ReturnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(ReturnParam);
                        Command.Parameters.AddWithValue("@ID", (long)ID);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        if (string.IsNullOrEmpty(ImagePathOutputParam.Value.ToString()))
                        {
                            ImagePath = null;
                        }
                        else
                        {
                            ImagePathOutputParam.Value.ToString();
                        }

                        IsDeleted = Convert.ToInt32(ReturnParam.Value) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);

            }
            return IsDeleted;
        }

        static public bool Delete(string SKU, out string ImagePath)
        {
            bool IsDeleted = false;
            ImagePath = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SSP_DeleteSupplier'sProductBySKU", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        SqlParameter ImagePathOutputParam = new SqlParameter("@ImagePath",
                            SqlDbType.NVarChar, 255);
                        ImagePathOutputParam.Direction = ParameterDirection.Output;
                        Command.Parameters.Add(ImagePathOutputParam);
                        SqlParameter ReturnParam = new SqlParameter("@OutPut", SqlDbType.Int);
                        ReturnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(ReturnParam);
                        Command.Parameters.AddWithValue("@SKU", SKU);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        if (string.IsNullOrEmpty(ImagePathOutputParam.Value.ToString()))
                        {
                            ImagePath = null;
                        }
                        else
                        {
                            ImagePathOutputParam.Value.ToString();
                        }

                        IsDeleted = Convert.ToInt32(ReturnParam.Value) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsDeleted;
        }

        static public bool Delete(uint ProductID, uint SupplierID, out string ImagePath)
        {
            bool IsDeleted = false;
            ImagePath = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteSupplier'sProductBySupplierIDAndProductID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        SqlParameter ImagePathOutputParam = new SqlParameter("@ImagePath",
                            SqlDbType.NVarChar, 255);
                        ImagePathOutputParam.Direction = ParameterDirection.Output;
                        Command.Parameters.Add(ImagePathOutputParam);
                        SqlParameter ReturnParam = new SqlParameter("@OutPut", SqlDbType.Int);
                        ReturnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(ReturnParam);
                        Command.Parameters.AddWithValue("@ProductID", (long)ProductID);
                        Command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        if (string.IsNullOrEmpty(ImagePathOutputParam.Value.ToString()))
                        {
                            ImagePath = null;
                        }
                        else
                        {
                            ImagePathOutputParam.Value.ToString();
                        }

                        IsDeleted = Convert.ToInt32(ReturnParam.Value) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsDeleted;
        }

        static public bool Find(uint ID, ref float? UnitPrice, ref uint? InitialStockQuantity,
            ref uint? CreatedUserID, ref string SKU, ref string ImagePath
            , ref uint? SupplierID, ref uint? ProductID, ref short? LowStockThreshold,
            ref DateTime? InitialDate)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetSupplier'sProductByID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ID", (long)ID);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                UnitPrice = (float)(decimal)Reader["UnitPrice"];
                                InitialStockQuantity = (uint)(int)Reader["InitialStockQuantity"];
                                CreatedUserID = (uint)(long)Reader["CreatedUserID"];
                                SKU = (string)Reader["SKU"];
                                if (Reader["ImagePath"] != DBNull.Value)
                                    ImagePath = (string)Reader["ImagePath"];
                                else
                                    ImagePath = null;
                                SupplierID = (uint)(long)Reader["SupplierID"];
                                ProductID = (uint)(long)Reader["ProductID"];
                                LowStockThreshold = (short)Reader["LowStockThreshold"];
                                InitialDate = (DateTime)Reader["InitialDate"];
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


        static public bool Find(string SKU, ref uint? ID, ref float? UnitPrice, ref uint? InitialStockQuantity,
            ref uint? CreatedUserID, ref string ImagePath
            , ref uint? SupplierID, ref uint? ProductID, ref short? LowStockThreshold,
            ref DateTime? InitialDate)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetSupplier'sProductBySKU", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@SKU", SKU);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                UnitPrice = (float)(decimal)Reader["UnitPrice"];
                                InitialStockQuantity = (uint)(int)Reader["InitialStockQuantity"];
                                CreatedUserID = (uint)(long)Reader["CreatedUserID"];
                                ID = (uint)(long)Reader["ID"];
                                if (Reader["ImagePath"] != DBNull.Value)
                                    ImagePath = (string)Reader["ImagePath"];
                                else
                                    ImagePath = null;
                                SupplierID = (uint)(long)Reader["SupplierID"];
                                ProductID = (uint)(long)Reader["ProductID"];
                                LowStockThreshold = (short)Reader["LowStockThreshold"];
                                InitialDate = (DateTime)Reader["InitialDate"];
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

        static public bool Find(uint SupplierID, uint ProductID, ref uint? ID, ref float? UnitPrice, ref uint? InitialStockQuantity,
            ref uint? CreatedUserID, ref string SKU, ref string ImagePath
            , ref short? LowStockThreshold,
            ref DateTime? InitialDate)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetSupplier'sProductBySupplierIDAndProductID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductID", (long)ProductID);
                        Command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                ID = (uint)(long)Reader["ID"];
                                UnitPrice = (float)(decimal)Reader["UnitPrice"];
                                InitialStockQuantity = (uint)(int)Reader["InitialStockQuantity"];
                                CreatedUserID = (uint)(long)Reader["CreatedUserID"];
                                SKU = (string)Reader["SKU"];
                                if (Reader["ImagePath"] != DBNull.Value)
                                    ImagePath = (string)Reader["ImagePath"];
                                else
                                    ImagePath = null;

                                LowStockThreshold = (short)Reader["LowStockThreshold"];
                                InitialDate = (DateTime)Reader["InitialDate"];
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

        static public bool IsSKU_Used(string SKU)
        {
            bool IsUsed = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsSKU_Used", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@SKU", SKU);
                        SqlParameter ReturnParam = new SqlParameter("@OutPut", SqlDbType.Int);
                        ReturnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(ReturnParam);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        IsUsed = Convert.ToInt32(ReturnParam.Value) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsUsed;
        }

        static public bool IsSupplierHasAlreadyThisProduct(uint SupplierID, uint ProductID)
        {
            bool IsUsed = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsSupplierHasAlreadyThisProduct", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ProductID", (long)ProductID);
                        Command.Parameters.AddWithValue("@SupplierID", (long)SupplierID);
                        SqlParameter ReturnParam = new SqlParameter("@OutPut", SqlDbType.Int);
                        ReturnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(ReturnParam);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        IsUsed = Convert.ToInt32(ReturnParam.Value) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return IsUsed;
        }

        static public DataTable List()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_ListSuppliere'sProducts", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                dt.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dt;
        }

        async static public Task<DataTable> ListAsync()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_ListSuppliere'sProducts", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();
                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dt.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return dt;
        }

        static public int GetNumberOfProduct(int ID)
        {
            int NumberOfProducts = 0;
            try
            {
                using(SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using(SqlCommand Command = new SqlCommand("SP_CalculateNumberOfProductInTheInventory", Connection))
                    {
                        Command.CommandType= CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ID" , ID);
                        SqlParameter returnParam = new SqlParameter("@ReturnParam", SqlDbType.Int);
                        returnParam.Direction = ParameterDirection.ReturnValue;
                        Command.Parameters.Add(returnParam);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        if(returnParam.Value != DBNull.Value)
                        {
                            NumberOfProducts = (int) returnParam.Value;
                        }
                    }
                }
            }

            catch(Exception ex)
            {
                OnErrorOccur?.Invoke(ex);
            }
            return NumberOfProducts;
        }


        static public bool? IsProductHasLowStockLevel(uint Supplier_sProductID )
        {
            bool? IsLowStockLevel = null;
            try
            {

                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsProductLowStockLevel", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@Supplier_sProductID", (long)Supplier_sProductID);
                        SqlParameter outPutParameter = new SqlParameter("@IsLowStockLevel", SqlDbType.Bit);
                        outPutParameter.Direction = ParameterDirection.Output;
                        Command.Parameters.Add(outPutParameter);
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        IsLowStockLevel = (bool?)outPutParameter.Value;
                    }
                }
            }catch(Exception e)
            {
                OnErrorOccur?.Invoke(e);
            }
            return IsLowStockLevel;

        }


    }
}
