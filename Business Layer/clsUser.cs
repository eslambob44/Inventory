
using Business_Layer;
using Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace DVLD_BusinessLayer
{
    public class clsUser
    {
        enum enMode { Update, AddNew };

        private enMode _Mode;
        private uint? _PersonID;

        public uint? PersonID
        {
            get
            {
                return _PersonID;
            }
            set
            {
                if (_Mode == enMode.AddNew)
                {
                    _PersonID = value;
                }
            }
        }

        clsPerson _Person;
        public clsPerson Person
        {
            get { return _Person; }
        }
        private uint? _UserID;
        public uint? UserID { get { return _UserID; } }
        public string UserName { get; set; }
        public bool? IsActive { get; set; }
        private string _Password;
        public string Password
        {
            set
            {
                if (_Mode == enMode.AddNew)
                    this._Password = clsCryptography.Hash(value);
            }
        }

        

        static clsUser()
        {
            clsUserData.ErrorEvent += clsLogger.Log;
            clsLogger.SourceName = ConfigurationManager.AppSettings["SourceName"];
        }

        private clsUser(uint UserID, uint PersonID, string UserName, bool IsActive)
        {
            this._UserID = UserID;
            this._PersonID = PersonID;
            _Person = clsPerson.Find(_PersonID.Value);    
            this.UserName = UserName;
            this.IsActive = IsActive;
            _Mode = enMode.Update;
        }

        /// <summary>
        /// Get object to add new user to database
        /// </summary>
        public clsUser()
        {
            this.IsActive = false;
            this._UserID = null;
            this._PersonID = null;
            this.UserName = null;
            this._Password = null;
            _Mode = enMode.AddNew;
        }


        /// <summary>
        /// Find user from database
        /// </summary>
        /// <param name="UserID"></param>
        /// <returns>An object full of user data if userID is in the database</returns>
        static public clsUser Find(uint UserID)
        {
            uint? PersonID =null;
            string UserName = null;
            bool? IsActive = false;
            bool IsFound = clsUserData.Find(UserID, ref UserName, ref PersonID , ref IsActive);
            if (IsFound)
            {
                return new clsUser(UserID, PersonID.Value, UserName, IsActive.Value);
            }
            else return null;
        }


        /// <summary>
        /// Find user from database
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <returns>An object full of user data if user name and password is correct</returns>
        static public clsUser Find(string UserName , string Password)
        {
            Password = clsCryptography.Hash(Password);
            uint? PersonID = null;
            bool? IsActive = false;
            uint? UserID = null;
            bool IsFound = clsUserData.Find(UserName , Password , ref UserID , ref PersonID , ref IsActive);
            if (IsFound)
            {
                return new clsUser(UserID.Value, PersonID.Value, UserName, IsActive.Value);
            }
            else return null;
        }

        
        /// <summary>
        /// delete user from database
        /// </summary>
        /// <param name="UserID"></param>
        /// <returns>if the deletion process is succeded or not</returns>
        static public bool DeleteUser(uint UserID)
        {
            return clsUserData.Delete(UserID);
        }

        private bool _UpdateUser()
        {
            return clsUserData.Update(_UserID.Value, UserName, IsActive.Value);
        }
        private uint? _AddNewUser()
        {
            return clsUserData.Insert( UserName, _Password, _PersonID.Value, IsActive.Value);
        }
        /// <summary>
        /// save user to database
        /// </summary>
        /// <returns></returns>
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Update:
                    return _UpdateUser();
                case enMode.AddNew:
                    uint? UserID = _AddNewUser();
                    if (UserID != null)
                    {
                        this._UserID = UserID;
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;
            }
            return false;
        }

        //static public int GetUserID(string UserName, string Password)
        //{
        //    Password = _Hash(Password);
        //    return clsUserData.GetUserID(UserName, Password);
        //}

        /// <summary>
        /// Find if the user is active or not
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        static public bool IsUserActive(uint UserId)
        {
            return clsUserData.IsActive(UserId);
        }
        /// <summary>
        /// Find if the current user is active or not
        /// </summary>
        /// <returns></returns>
        public bool IsUserActive()
        {
            return IsUserActive(_UserID.Value);
        }

        //public bool IsCorrectPassword(string Password)
        //{
        //    Password = _Hash(Password);
        //    return clsUserData.IsCorrectPassword(_UserID, Password);
        //}


        /// <summary>
        /// change current user password
        /// </summary>
        /// <param name="OldPassword"></param>
        /// <param name="NewPassword"></param>
        /// <returns>if the process is succeded or not (if failed 3 times the user will be locked)</returns>
        public bool ChangePassword(string OldPassword, string NewPassword)
        {
            OldPassword = clsCryptography.Hash(OldPassword);
            NewPassword = clsCryptography.Hash(NewPassword);
            return clsUserData.ChangePassword(_UserID.Value, OldPassword, NewPassword);
        }
        /// <summary>
        /// list all users
        /// </summary>
        /// <returns></returns>
        static public DataTable ListUsers()
        {
            return clsUserData.List();
        }
        /// <summary>
        /// list all users asynchronously
        /// </summary>
        /// <returns></returns>
        async static public Task<DataTable> ListUsersAsync()
        {
            return await clsUserData.ListAsync();
        }

        /// <summary>
        /// find if this person is a user already
        /// </summary>
        /// <param name="PersonID"></param>
        /// <returns></returns>
        static public bool IsPersonAUser(uint PersonID)
        {
            return clsUserData.IsUserExists(PersonID);
        }
        /// <summary>
        /// find is this username already used or not
        /// </summary>
        /// <param name="UserName"></param>
        /// <returns></returns>
        static public bool IsUserNameUsed(string UserName)
        {
            return clsUserData.IsUserExists(UserName);
        }

        public bool IsCorrectPassword(string Password)
        {
            Password = clsCryptography.Hash(Password);
            return clsUserData.IsCorrectPassword(_UserID.Value, Password);
        }


    }
}
