using Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace Business_Layer
{
    /// <summary>
    /// a class that represent an actual person in the database
    /// </summary>
    public class clsPerson
    {
        private enum enMode { AddNew , Update}
        private enMode _Mode;
        public uint? ID { get; private set; }
        public string NationalNumber { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }  
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName { get
            {
                StringBuilder FName = new StringBuilder(FirstName);
                
                FName.Append(string.IsNullOrEmpty(SecondName) ? null : $" {SecondName}");
                FName.Append((string.IsNullOrEmpty(ThirdName)) ? null : $" {ThirdName}");
                FName.Append($" {LastName}");
                return FName.ToString();
            } 
        }
        public DateTime? DateOfBirth { get; set; }
        public short? Age { get
            {
                return GetAge();
            } 
        }
        public string ImagePath { get; set; }
        private string _OriginalImagePath;

        private short? GetAge()
        {
            if (DateOfBirth == null) return null;

            DateTime Now = DateTime.Now;
            short? Age = (short?)(Now.Year - DateOfBirth.Value.Year);
            Now = Now.AddYears(-Age.Value);
            return (Now < DateOfBirth.Value) ? (short?)(Age.Value - 1) : Age;
        }

        public enum enGender { Male=0, Female=1}
        public enGender? Gender { get; set; }
        public string Phone { get; set; }
        
        static clsPerson()
        {

            clsLogger.SourceName = ConfigurationManager.AppSettings["SourceName"];
            clsPersonData.ErrorEvent += clsLogger.Log;
        }
        

        /// <summary>
        /// the constructor if you want to add a person
        /// </summary>
        public clsPerson()
        {
            
            _Mode = enMode.AddNew;
            ID = null;
            NationalNumber = null;
            FirstName = null;
            SecondName = null;
            ThirdName = null;
            LastName = null;
            DateOfBirth = null;
            Gender = null;
            Phone = null;
            ImagePath = null;
            _OriginalImagePath = null;
        }



        private clsPerson ( uint iD, string NationalNumber ,  string firstName, string secondName
            , string thirdName, string lastName, DateTime? dateOfBirth, enGender? gender
            , string phone , string ImagePath)
        {
            
            _Mode = enMode.Update;
            ID = iD;
            this.NationalNumber = NationalNumber;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Phone = phone;
            this.ImagePath = ImagePath;
            _OriginalImagePath = ImagePath;
        }
        /// <summary>
        /// Find Person by Person ID
        /// </summary>
        /// <param name="PersonID"></param>
        /// <returns>Returns an object full of person info and null if personID is not found in database</returns>
        static public clsPerson Find(uint PersonID)
        {
            string FirstName , SecondName, ThirdName,LastName , Phone , NationalNo , ImagePath;  
            FirstName= SecondName=ThirdName = LastName= Phone= NationalNo =ImagePath= null;   
            DateTime? DateOfBirth = null;
            byte? Gender = null;
            if(clsPersonData.Find((int)PersonID, ref NationalNo, ref FirstName , ref SecondName , ref ThirdName , ref LastName , ref DateOfBirth
                , ref Gender , ref Phone , ref ImagePath))
            {
                return new clsPerson(PersonID , NationalNo, FirstName , SecondName , ThirdName 
                    ,LastName,DateOfBirth,(enGender)Gender , Phone , ImagePath); 
            }
            else return null;
            
        }


        /// <summary>
        /// Find Person by National Number
        /// </summary>
        /// <param name="NationalNumber"></param>
        /// <returns>Returns an object full of person info and null if National number is not found in database</returns>
        static public clsPerson Find(string NationalNumber)
        {
            string FirstName, SecondName, ThirdName, LastName, Phone , ImagePath;
            FirstName = SecondName = ThirdName = LastName = Phone = ImagePath = null;
            DateTime? DateOfBirth = null;
            byte? Gender = null;
            int? PersonID = null;
            if (clsPersonData.Find(NationalNumber, ref PersonID, ref FirstName, ref SecondName
                , ref ThirdName, ref LastName, ref DateOfBirth
                , ref Gender, ref Phone , ref ImagePath))
            {
                return new clsPerson((uint)PersonID.Value, NationalNumber, FirstName, SecondName
                    , ThirdName, LastName, DateOfBirth, (enGender)Gender, Phone, ImagePath);
            }
            else return null;
        }

        /// <summary>
        /// Delete Person from database
        /// </summary>
        /// <param name="PersonID"></param>
        /// <returns>return if the person is deleted or he is linked to another entity</returns>
        static public bool Delete(uint PersonID)
        {
            return clsPersonData.Delete((int)PersonID);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns>data table of all people in the database</returns>
        async static public Task<DataTable> ListAsync()
        {
            return await clsPersonData.ListAsync();
        }

        static public DataTable List()
        {
            return clsPersonData.List();
        }

        string GetNewImagePath(string OldImagePath)
        {
            string ImagesPath = ConfigurationManager.AppSettings["Images Path"].ToString();
            OldImagePath = clsIO.CopyImageIntoFolderWithNewUniqueName(OldImagePath, ImagesPath);
            return OldImagePath;
        }

        private bool _Update()
        {
            if(ImagePath != _OriginalImagePath)
            {

                ImagePath = GetNewImagePath(ImagePath);
            }

            bool IsUpdated =  clsPersonData.Update((int)ID , NationalNumber, FirstName, SecondName
                , ThirdName,LastName,DateOfBirth.Value , (byte)Gender , Phone, ImagePath) ;

            if(IsUpdated)
            {
                if (ImagePath != _OriginalImagePath)
                {
                    _DeleteImage(_OriginalImagePath);
                    _OriginalImagePath = ImagePath;
                }
            }
            else
            {
                if (ImagePath != _OriginalImagePath)
                {
                    _DeleteImage(ImagePath);
                    ImagePath = _OriginalImagePath;
                }
            }
            return IsUpdated;
        }

        //void _SetImagePath()
        //{
        //    if (ImagePath != null)
        //    {
        //        Guid guid = Guid.NewGuid();
        //        string ImageExtension = Path.GetExtension(ImagePath);
        //        string NewImagePath = "C:\\Inventory-Images\\" + guid.ToString() 
        //            + ImageExtension;
        //        if (clsIO.CopyFileIntoFolder(ImagePath, NewImagePath))
        //        {
        //            ImagePath = NewImagePath;
        //        }
        //    }
        //}

        void _DeleteImage(string ImagePath)
        {
            clsIO.DeleteFile(ImagePath);
        }

        private bool _AddNew()
        {

            ImagePath = GetNewImagePath(ImagePath);

            uint? ID = clsPersonData.Insert(NationalNumber, FirstName, SecondName, ThirdName
                , LastName, DateOfBirth.Value, (byte)Gender, Phone, ImagePath);
            if (ID.HasValue)
            {
                this.ID = ID;
                return true;
            }
            else 
            {
                _DeleteImage(ImagePath);
                return false;
            }
        }
        /// <summary>
        /// save the current person into database
        /// if you get the object from the default constructor the person will be inserted
        /// if you get the object from the find method or after using this method to insert a person the person will be updated
        /// </summary>
        /// <returns>if person saved to the database</returns>
        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if(_AddNew())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else return false ;
                case enMode.Update:
                    return _Update();
                default:
                    return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="PersonID"></param>
        /// <returns>return if the person is exists</returns>
        static public bool IsPersonExists(uint PersonID)
        {
            return clsPersonData.IsPersonExists(PersonID);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="NationalNumber"></param>
        /// <returns>return if the person is exists</returns>
        static public bool IsPersonExists(string NationalNumber)
        {
            return clsPersonData.IsPersonExists(NationalNumber);
        }

    }
}
