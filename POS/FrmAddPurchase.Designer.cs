namespace POS
{
    partial class FrmAddPurchase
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
            cbVendors = new ComboBox();
            cbProducts = new ComboBox();
            dgPurchaseDetails = new DataGridView();
            txtTotalAmount = new TextBox();
            button1 = new Button();
            btnAddVendor = new Button();
            btnAddProduct = new Button();
            ((System.ComponentModel.ISupportInitialize)dgPurchaseDetails).BeginInit();
            SuspendLayout();
            // 
            // cbVendors
            // 
            cbVendors.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cbVendors.FormattingEnabled = true;
            cbVendors.Location = new Point(12, 12);
            cbVendors.Name = "cbVendors";
            cbVendors.Size = new Size(262, 53);
            cbVendors.TabIndex = 0;
            // 
            // cbProducts
            // 
            cbProducts.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cbProducts.FormattingEnabled = true;
            cbProducts.Location = new Point(346, 12);
            cbProducts.Name = "cbProducts";
            cbProducts.Size = new Size(641, 53);
            cbProducts.TabIndex = 1;
            cbProducts.SelectedValueChanged += cbProducts_SelectedValueChanged;
            // 
            // dgPurchaseDetails
            // 
            dgPurchaseDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgPurchaseDetails.Location = new Point(12, 71);
            dgPurchaseDetails.Name = "dgPurchaseDetails";
            dgPurchaseDetails.RowHeadersWidth = 51;
            dgPurchaseDetails.Size = new Size(1040, 387);
            dgPurchaseDetails.TabIndex = 2;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Enabled = false;
            txtTotalAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            txtTotalAmount.Location = new Point(12, 474);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(262, 52);
            txtTotalAmount.TabIndex = 3;
            txtTotalAmount.Text = "1250.00";
            txtTotalAmount.TextAlign = HorizontalAlignment.Right;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            button1.Location = new Point(870, 465);
            button1.Name = "button1";
            button1.Size = new Size(182, 69);
            button1.TabIndex = 4;
            button1.Text = "Ruaj";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnAddVendor
            // 
            btnAddVendor.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            btnAddVendor.Location = new Point(280, 12);
            btnAddVendor.Name = "btnAddVendor";
            btnAddVendor.Size = new Size(60, 53);
            btnAddVendor.TabIndex = 5;
            btnAddVendor.Text = "+";
            btnAddVendor.UseVisualStyleBackColor = true;
            btnAddVendor.Click += btnAddVendor_Click;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            btnAddProduct.Location = new Point(993, 11);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(60, 53);
            btnAddProduct.TabIndex = 6;
            btnAddProduct.Text = "+";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // FrmAddPurchase
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1064, 546);
            Controls.Add(btnAddProduct);
            Controls.Add(btnAddVendor);
            Controls.Add(button1);
            Controls.Add(txtTotalAmount);
            Controls.Add(dgPurchaseDetails);
            Controls.Add(cbProducts);
            Controls.Add(cbVendors);
            Name = "FrmAddPurchase";
            Text = "Shto fature blerje - POS";
            Load += FrmAddPurchase_Load;
            ((System.ComponentModel.ISupportInitialize)dgPurchaseDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbVendors;
        private ComboBox cbProducts;
        private DataGridView dgPurchaseDetails;
        private TextBox txtTotalAmount;
        private Button button1;
        private Button btnAddVendor;
        private Button btnAddProduct;
    }
}