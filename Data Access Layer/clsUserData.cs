using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    static public class clsUserData
    {
        static public event Action<Exception> ErrorEvent;
        static public uint? Insert(string UserName , string Password , uint PersonID , bool IsLocked)
        {
            uint? UserID = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"INSERT INTO [dbo].[Users]
                                       ([UserName],[Password],[PersonID],[IsLocked])
                                 VALUES (@UserName,@Password,@PersonID,@IsLocked);
                                 Select SCOPE_IDENTITY();";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserName", UserName);
                        Command.Parameters.AddWithValue("@Password", Password);
                        Command.Parameters.AddWithValue("@PersonID", PersonID);
                        Command.Parameters.AddWithValue("@IsLocked", IsLocked);

                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        if (Result != null && uint.TryParse(Result.ToString(), out uint Temp))
                        {
                            UserID = Temp;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorEvent?.Invoke(ex); 
            }
            return UserID;
        }

        static public bool Update (uint UserID , string UserName 
             , uint PersonID , bool IsLocked)
        {
            bool IsUpdated = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"UPDATE [dbo].[Users]
                              SET [UserName] = @UserName
                                 ,[PersonID] = @PersonID
                                 ,[IsLocked] = @IsLocked
                            WHERE UserID = @UserID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserID", UserID);
                        Command.Parameters.AddWithValue("@UserName", UserName);
                        Command.Parameters.AddWithValue("@PersonID", PersonID);
                        Command.Parameters.AddWithValue("@IsLocked", IsLocked);
                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsUpdated = RowsAffected > 0;
                    }
                }
            }catch(Exception ex) 
            {
                ErrorEvent?.Invoke(ex);
            }
            return IsUpdated;

        }

        static public bool Delete(uint UserID)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Delete From Users Where UserID = @UserID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserID", UserID);

                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsDeleted = RowsAffected > 0;
                    }
                }
            }catch(Exception ex)
            {
                ErrorEvent?.Invoke(ex);
            }
            return IsDeleted;
        }

        static public bool Find(uint UserID , ref string UserName
            , ref uint? PersonID , ref bool? IsLocked)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Users Where UserID = @UserID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserID", UserID);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                UserName = Reader["UserName"].ToString();
                                PersonID = (uint)(long)Reader["PersonID"];
                                IsLocked = (bool)Reader["IsLocked"];
                            }
                        }
                    }
                }
            }catch( Exception ex )
            {
                ErrorEvent?.Invoke(ex);
            }
            return IsFound;

        }

        static public bool Find(  string UserName,  string Password,ref uint? UserID
            , ref uint? PersonID , ref bool? IsLocked)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From Users 
                                Where UserName = @UserName And Password = @Password";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserName", UserName);
                        Command.Parameters.AddWithValue("@Password", Password);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                UserID = (uint)(long)Reader["UserID"];
                                PersonID = (uint)(long)Reader["PersonID"];
                                IsLocked = (bool)Reader["IsLocked"];
                            }
                        }
                    }
                }
            }catch(Exception ex )
            {
                ErrorEvent?.Invoke(ex );
            }
            return IsFound;

        }

        static public bool IsUserExists(string UserName)
        {
            return IsUserExists("UserName" , UserName);
        }

        static public bool IsUserExists(uint PersonID)
        {
            return IsUserExists("PersonID" , (long)PersonID);
        }
        static private bool IsUserExists(string ColumnName ,object ColumnValue)
        {
            bool IsExists = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = $@"Select 1 From Users Where {ColumnName} = @{ColumnName}";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue($"@{ColumnName}", ColumnValue);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        IsExists = Result != null;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorEvent?.Invoke(ex);
            }
            return IsExists;
        }

        static public DataTable List()
        {
            DataTable dtUsers = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select UserID as [User ID] ,
                                FullName as [Full Name] , UserName as [User Name] 
                                , IsLocked as [Is Locked]";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                dtUsers.Load(Reader);
                            }
                        }
                    }
                }
            }catch(Exception ex) { ErrorEvent?.Invoke(ex);}
            return dtUsers;
        }

        async static public Task<DataTable> ListAsync()
        {
            DataTable dtUsers = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select UserID as [User ID] ,
                                FullName as [Full Name] , UserName as [User Name] 
                                , IsLocked as [Is Locked]";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();
                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dtUsers.Load(Reader);
                            }
                        }
                    }
                }
            }catch(Exception ex)
            { ErrorEvent?.Invoke(ex);}
            return dtUsers;


        }

        static public bool ChangePassword(uint UserID , string OldPassword , string NewPassword)
        {
            bool IsPasswordChanged = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"UPDATE [dbo].[Users]
                              SET 
                                 [Password] = @NewPassword
                            WHERE UserID = @UserID and Password = @OldPassword";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserID", UserID);

                        Command.Parameters.AddWithValue("@NewPassword", NewPassword);
                        Command.Parameters.AddWithValue("@OldPassword", OldPassword);

                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsPasswordChanged = RowsAffected > 0;
                    }
                }
            }catch(Exception ex)
            { ErrorEvent?.Invoke(ex);}
            return IsPasswordChanged;

        }

        static public bool IsLocked(uint UserID)
        {
            bool IsUserLocked = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select IsLocked 
                                    Where UserID = @UserID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserID", UserID);
                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        if (Result != null && bool.TryParse(Result.ToString() , out bool Temp))
                        {
                            IsUserLocked = Temp;
                        }
                    }
                }

                
            }
            catch (Exception ex) { ErrorEvent?.Invoke(ex); }
            return IsUserLocked;
        }

        static public bool UpdateLockInto(uint UserID , bool IsLocked)
        {
            bool IsPasswordChanged = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"UPDATE [dbo].[Users]
                              SET 
                                 [IsLocked] = @IsLocked
                            WHERE UserID = @UserID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@UserID", UserID);

                        
                        Command.Parameters.AddWithValue("@IsLocked", IsLocked);

                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsPasswordChanged = RowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            { ErrorEvent?.Invoke(ex); }
            return IsPasswordChanged;

        }

    }
}
