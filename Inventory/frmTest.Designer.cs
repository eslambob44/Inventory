namespace Inventory
{
    partial class frmTest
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
            this.ctrlShowSuppliers_ProductInfo1 = new Inventory.Supplier_sProduct.Controls.ctrlShowSuppliers_ProductInfo();
            this.SuspendLayout();
            // 
            // ctrlShowSuppliers_ProductInfo1
            // 
            this.ctrlShowSuppliers_ProductInfo1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlShowSuppliers_ProductInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlShowSuppliers_ProductInfo1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ctrlShowSuppliers_ProductInfo1.Location = new System.Drawing.Point(13, 5);
            this.ctrlShowSuppliers_ProductInfo1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctrlShowSuppliers_ProductInfo1.Name = "ctrlShowSuppliers_ProductInfo1";
            this.ctrlShowSuppliers_ProductInfo1.Size = new System.Drawing.Size(782, 538);
            this.ctrlShowSuppliers_ProductInfo1.TabIndex = 0;
            // 
            // frmTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 727);
            this.Controls.Add(this.ctrlShowSuppliers_ProductInfo1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmTest";
            this.Text = "frmTest";
            this.Load += new System.EventHandler(this.frmTest_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Supplier_sProduct.Controls.ctrlShowSuppliers_ProductInfo ctrlShowSuppliers_ProductInfo1;
    }
}