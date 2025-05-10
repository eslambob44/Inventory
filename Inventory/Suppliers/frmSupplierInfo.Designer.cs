namespace Inventory.Suppliers
{
    partial class frmSupplierInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupplierInfo));
            this.btnClose = new System.Windows.Forms.Button();
            this.lblFormName = new System.Windows.Forms.Label();
            this.ctrlShowSupplierInfo1 = new Inventory.Suppliers.Controls.ctrlShowSupplierInfo();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnClose.Location = new System.Drawing.Point(653, 181);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(127, 43);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblFormName
            // 
            this.lblFormName.AutoSize = true;
            this.lblFormName.Font = new System.Drawing.Font("Modern No. 20", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(7)))), ((int)(((byte)(13)))));
            this.lblFormName.Location = new System.Drawing.Point(293, 9);
            this.lblFormName.Name = "lblFormName";
            this.lblFormName.Size = new System.Drawing.Size(206, 36);
            this.lblFormName.TabIndex = 30;
            this.lblFormName.Text = "Supplier Info";
            // 
            // ctrlShowSupplierInfo1
            // 
            this.ctrlShowSupplierInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlShowSupplierInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlShowSupplierInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlShowSupplierInfo1.Location = new System.Drawing.Point(12, 48);
            this.ctrlShowSupplierInfo1.Message = "Cannot find supplier";
            this.ctrlShowSupplierInfo1.Name = "ctrlShowSupplierInfo1";
            this.ctrlShowSupplierInfo1.Size = new System.Drawing.Size(768, 127);
            this.ctrlShowSupplierInfo1.TabIndex = 0;
            // 
            // frmSupplierInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(792, 243);
            this.Controls.Add(this.ctrlShowSupplierInfo1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblFormName);
            this.Name = "frmSupplierInfo";
            this.Text = "frmSupplierInfo";
            this.Load += new System.EventHandler(this.frmSupplierInfo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblFormName;
        private Controls.ctrlShowSupplierInfo ctrlShowSupplierInfo1;
    }
}