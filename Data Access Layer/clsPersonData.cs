using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    static public class clsPersonData
    {

        static public event Action<Exception> ErrorEvent;
        static public uint? Insert(string NationalNo,string FirstName, string SecondName, string ThirdName, string LastName
            , DateTime DateOfBirth, byte Gender, string Phone , string ImagePath)
        {
            uint? PersonID = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Insert Into People (FirstName , SecondName , ThirdName 
                                    , LastName 
                                    , DateOfBirth , Phone , Gender , NationalNo , ImagePath)
                                    Values
                                    (@FirstName , @SecondName,@ThirdName,@LastName,@DateOfBirth
                                    ,@Phone,@Gender,@NationalNo,@ImagePath);
                                    Select SCOPE_IDENTITY();";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@NationalNo", NationalNo);
                        Command.Parameters.AddWithValue("@FirstName", FirstName);
                        if (string.IsNullOrEmpty(SecondName))
                            Command.Parameters.AddWithValue("@SecondName", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@SecondName", SecondName);

                        if (string.IsNullOrEmpty(ThirdName))
                            Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@ThirdName", ThirdName);
                        Command.Parameters.AddWithValue("@LastName", LastName);
                        Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                        Command.Parameters.AddWithValue("@Phone", Phone);
                        Command.Parameters.AddWithValue("@Gender", Gender);

                        if (string.IsNullOrEmpty(ImagePath))
                            Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@ImagePath", ImagePath);

                        Connection.Open();
                        object Result = Command.ExecuteScalar();
                        if (Result != null && uint.TryParse(Result.ToString(), out uint Temp))
                            PersonID = Temp;
                    }
                }
            }
            catch(Exception e)
            {
                ErrorEvent?.Invoke(e);
            }
            return PersonID;
        }

        static public bool Update(int PersonID , string NationalNo, string FirstName, string SecondName, string ThirdName
            , string LastName, DateTime DateOfBirth, byte Gender, string Phone , string ImagePath)
        {
            bool IsUpdated = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"UPDATE [dbo].[People]
                                  SET 
                                      NationalNo = @NationalNo
                                     ,[FirstName] = @FirstName
                                     ,[SecondName] = @SecondName
                                     ,[ThirdName] = @ThirdName
                                     ,[LastName] = @LastName
                                     ,[DateOfBirth] =@DateOfBirth
                                     ,[Phone] = @Phone
                                     ,[Gender] =@Gender
                                     ,[ImagePath] = @ImagePath
                                WHERE PersonID = @PersonID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@NationalNo", NationalNo);
                        Command.Parameters.AddWithValue("@PersonID", PersonID);
                        Command.Parameters.AddWithValue("@FirstName", FirstName);
                        if (string.IsNullOrEmpty(SecondName))
                            Command.Parameters.AddWithValue("@SecondName", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@SecondName", SecondName);

                        if (string.IsNullOrEmpty(ThirdName))
                            Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@ThirdName", ThirdName);
                        Command.Parameters.AddWithValue("@LastName", LastName);
                        Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                        Command.Parameters.AddWithValue("@Phone", Phone);
                        Command.Parameters.AddWithValue("@Gender", Gender);
                        if (string.IsNullOrEmpty(ImagePath))
                            Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                        else
                            Command.Parameters.AddWithValue("@ImagePath", ImagePath);
                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsUpdated = RowsAffected > 0;


                    }
                }
            }
            catch (Exception e)
            {
                ErrorEvent?.Invoke(e);
            }
            return IsUpdated;
        }

        static public bool Delete(int PersonID)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"DELETE FROM [dbo].[People]
                                WHERE PersonID = @PersonID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@PersonID", PersonID);

                        Connection.Open();
                        int RowsAffected = Command.ExecuteNonQuery();
                        IsDeleted = RowsAffected > 0;
                    }
                }
            }
            catch (Exception e)
            {
                ErrorEvent?.Invoke(e);
            }
            return IsDeleted;
        }

        static public bool Find(int PersonID,ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName,
            ref string LastName, ref DateTime? DateOfBirth, ref byte? Gender, ref string Phone , ref string ImagePath)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From People
                                    Where PersonID = @PersonID";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@PersonID", PersonID);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                NationalNo = (string)Reader["NationalNo"];
                                FirstName = (string)Reader["FirstName"];
                                SecondName = (Reader["SecondName"] == DBNull.Value) ? null : (string)Reader["SecondName"];
                                ThirdName = (Reader["ThirdName"] == DBNull.Value) ? null : (string)Reader["ThirdName"];
                                LastName = (string)Reader["LastName"];
                                DateOfBirth = (DateTime)Reader["DateOfBirth"];
                                Gender = (byte)Reader["Gender"];
                                Phone = (string)Reader["Phone"];
                                ImagePath = (Reader["ImagePath"] != DBNull.Value) ? (string)Reader["ImagePath"] : null;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorEvent?.Invoke(e);
            }
            return IsFound;
        }


        static public bool Find(string NationalNo , ref int? PersonID, ref string FirstName, ref string SecondName, ref string ThirdName,
            ref string LastName, ref DateTime? DateOfBirth, ref byte? Gender, ref string Phone ,ref string ImagePath)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select * From People
                                    Where NationalNo = @NationalNo";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@NationalNo", NationalNo);
                        Connection.Open();
                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsFound = true;
                                PersonID = (int)(long)Reader["PersonID"];
                                FirstName = (string)Reader["FirstName"];
                                SecondName = (Reader["SecondName"] == DBNull.Value) ? null : (string)Reader["SecondName"];
                                ThirdName = (Reader["ThirdName"] == DBNull.Value) ? null : (string)Reader["ThirdName"];
                                LastName = (string)Reader["LastName"];
                                DateOfBirth = (DateTime)Reader["DateOfBirth"];
                                Gender = (byte)Reader["Gender"];
                                Phone = (string)Reader["Phone"];
                                ImagePath = (Reader["ImagePath"] != DBNull.Value) ? (string)Reader["ImagePath"] : null;

                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorEvent?.Invoke(e);
            }
            return IsFound;
        }

        async static public Task<DataTable> ListAsync()
        {
            DataTable dtPeople = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select PersonID as [Person ID] , NationalNo as[National Number] , [Full Name] = FirstName +
                                (case
                                	when SecondName is null then ''
                                	else ' '+SecondName
                                End)
                                +
                                (case
                                	when ThirdName is null then ''
                                	else ' '+ThirdName
                                End)
                                +' '+LastName
                                ,DateOfBirth as [Date Of Birth],Phone,
                                Gender = 
                                case
                                	when Gender = 0 then 'Male'
                                	else 'Female'
                                end
                                From People";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();

                        using ( SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dtPeople.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorEvent?.Invoke(e);
            }
            return dtPeople;
        }

         static public DataTable List()
        {
            DataTable dtPeople = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string Query = @"Select PersonID as [Person ID] , NationalNo as[National Number] , [Full Name] = FirstName +
                                (case
                                	when SecondName is null then ''
                                	else ' '+SecondName
                                End)
                                +
                                (case
                                	when ThirdName is null then ''
                                	else ' '+ThirdName
                                End)
                                +' '+LastName
                                ,DateOfBirth as [Date Of Birth],Phone,
                                Gender = 
                                case
                                	when Gender = 0 then 'Male'
                                	else 'Female'
                                end
                                From People";
                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();

                        using (SqlDataReader Reader =  Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                dtPeople.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorEvent?.Invoke(e);
            }
            return dtPeople;
        }

        static public bool IsPersonExists(uint PersonID)
        {
            bool IsExists = false;
            using(SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string Query = @" Select 1 from People Where PersonID = @PersonID";
                using(SqlCommand Command = new SqlCommand(Query , Connection))
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    IsExists = Result != null;
                }
            }
            return IsExists;
        }

        static public bool IsPersonExists(string NationalNumber)
        {
            bool IsExists = false;
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string Query = @" Select 1 from People Where NationalNo = @NationalNo";
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@NationalNo", NationalNumber);
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    IsExists = Result != null;
                }
            }
            return IsExists;
        }

    }
}
