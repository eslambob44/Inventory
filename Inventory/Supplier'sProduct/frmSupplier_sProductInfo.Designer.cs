namespace Inventory.Supplier_sProduct
{
    partial class frmSupplier_sProductInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupplier_sProductInfo));
            this.ctrlShowSuppliers_ProductInfo1 = new Inventory.Supplier_sProduct.Controls.ctrlShowSuppliers_ProductInfo();
            this.lblFormName = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ctrlShowSuppliers_ProductInfo1
            // 
            this.ctrlShowSuppliers_ProductInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlShowSuppliers_ProductInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlShowSuppliers_ProductInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlShowSuppliers_ProductInfo1.Location = new System.Drawing.Point(13, 50);
            this.ctrlShowSuppliers_ProductInfo1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctrlShowSuppliers_ProductInfo1.Message = "Cannot Find Product";
            this.ctrlShowSuppliers_ProductInfo1.Name = "ctrlShowSuppliers_ProductInfo1";
            this.ctrlShowSuppliers_ProductInfo1.Size = new System.Drawing.Size(782, 538);
            this.ctrlShowSuppliers_ProductInfo1.TabIndex = 0;
            // 
            // lblFormName
            // 
            this.lblFormName.AutoSize = true;
            this.lblFormName.Font = new System.Drawing.Font("Modern No. 20", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(7)))), ((int)(((byte)(13)))));
            this.lblFormName.Location = new System.Drawing.Point(228, 9);
            this.lblFormName.Name = "lblFormName";
            this.lblFormName.Size = new System.Drawing.Size(353, 36);
            this.lblFormName.TabIndex = 29;
            this.lblFormName.Text = "Supplier\'s Product Indo";
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnClose.Location = new System.Drawing.Point(636, 585);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(147, 43);
            this.btnClose.TabIndex = 30;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmSupplier_sProductInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(795, 645);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblFormName);
            this.Controls.Add(this.ctrlShowSuppliers_ProductInfo1);
            this.Name = "frmSupplier_sProductInfo";
            this.Text = "Supplier\'s Product Info";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.ctrlShowSuppliers_ProductInfo ctrlShowSuppliers_ProductInfo1;
        private System.Windows.Forms.Label lblFormName;
        private System.Windows.Forms.Button btnClose;
    }
}