using Business_Layer;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.People.Controls
{
    public partial class ctrlPersonImage : clsBaseControl
    {
        public ctrlPersonImage()
        {
            InitializeComponent();
        }

        public event Action<bool> EventUserImageChanged;

        public void UserImageChanged(bool IsPictureExist)
        {
            Action<bool> Handler = EventUserImageChanged;
            if (Handler != null)
            {
                Handler(IsPictureExist);
            }
        }

        private string _ImageLocation;
        public string ImageLocation { get { return _ImageLocation; } }

        public void SetImage(string imageLocation, clsPerson.enGender Gender)
        {
            if (File.Exists(imageLocation))
            {
                pbImage.ImageLocation = imageLocation;
            }
            else
            {
                pbImage.ImageLocation = null;
            }
            if (pbImage.ImageLocation != null)
            {
                _ImageLocation = imageLocation;
                UserImageChanged(true);
            }
            else
            {
                pbImage.Image = (Gender == clsPerson.enGender.Male) ? Properties.Resources.Male_512 : Properties.Resources.Female_512;
                _ImageLocation = null;
                UserImageChanged(false);
            }
        }
    }
}
