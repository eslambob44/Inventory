using Inventory.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory.Products.Controls
{
    public partial class ctrlMandatoryPictureBox : PictureBox
    {
        private Image _DefaultImage = Resources.Quesion_Mark_512;
        public Image DefaultImage 
        { 
            get 
            {
                return _DefaultImage;
            } 
            set 
            {
                if (value != null)
                {
                    _DefaultImage = value;
                    Image = _DefaultImage;
                    ErrorImage = _DefaultImage;
                }
            } 
        } 

        new public string ImageLocation
        {
            get  { return base.ImageLocation; }
            set 
            {
                base.ImageLocation = value;
                try
                {
                    base.Load();
                }
                catch(Exception ex)
                {
                    Image = DefaultImage;
                }


                onImageChanged?.Invoke(this, EventArgs.Empty);      
            }
            
        }
        public ctrlMandatoryPictureBox()
        {
            InitializeComponent();
            this.Image = DefaultImage;
            SizeMode = PictureBoxSizeMode.Zoom;
            this.Validating += ValidateImage;
            this.TabStop = false;
            this.SetStyle(ControlStyles.Selectable, true);
        }


        /*
            i set this attribute because i don't want the designer to set the image 
            because when it does that the default image is not equal to the image
        */
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        new public Image Image
        {
            get { return base.Image; }
            set 
            {
                base.Image = value;
                onImageChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public event EventHandler onImageChanged;



        private void ValidateImage(object sender , CancelEventArgs e)
        {
            e.Cancel = !IsValidImage();
        }
        /// <summary>
        /// Check if the image changed from the default image and not null
        /// </summary>
        /// <returns></returns>
        public bool IsValidImage()
        {
            return !(this.Image == null || this.Image == _DefaultImage || this.Image == ErrorImage);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }

    }
}
