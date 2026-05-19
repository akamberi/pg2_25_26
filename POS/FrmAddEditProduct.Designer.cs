namespace POS
{
    partial class FrmAddEditProduct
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
            label1 = new Label();
            txtProduct = new TextBox();
            label2 = new Label();
            cbxCategory = new ComboBox();
            txtPrice = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            txtStock = new NumericUpDown();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)txtPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtStock).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 0;
            label1.Text = "Produkti";
            // 
            // txtProduct
            // 
            txtProduct.Location = new Point(12, 32);
            txtProduct.Name = "txtProduct";
            txtProduct.Size = new Size(311, 27);
            txtProduct.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 62);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 2;
            label2.Text = "Kategoria";
            // 
            // cbxCategory
            // 
            cbxCategory.FormattingEnabled = true;
            cbxCategory.Items.AddRange(new object[] { "Elektronike", "Ushqime", "Veshje", "Hidrosanitare" });
            cbxCategory.Location = new Point(12, 85);
            cbxCategory.Name = "cbxCategory";
            cbxCategory.Size = new Size(311, 28);
            cbxCategory.TabIndex = 3;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(12, 139);
            txtPrice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(311, 27);
            txtPrice.TabIndex = 4;
            txtPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 116);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 5;
            label3.Text = "Cmimi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 169);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 7;
            label4.Text = "Gjendja";
            // 
            // txtStock
            // 
            txtStock.Location = new Point(12, 192);
            txtStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(311, 27);
            txtStock.TabIndex = 6;
            txtStock.TextAlign = HorizontalAlignment.Right;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(87, 225);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(133, 41);
            btnSave.TabIndex = 8;
            btnSave.Text = "Ruaj";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // FrmAddEditProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(335, 281);
            Controls.Add(btnSave);
            Controls.Add(label4);
            Controls.Add(txtStock);
            Controls.Add(label3);
            Controls.Add(txtPrice);
            Controls.Add(cbxCategory);
            Controls.Add(label2);
            Controls.Add(txtProduct);
            Controls.Add(label1);
            Name = "FrmAddEditProduct";
            Text = "Shto produkt - POS";
            Load += FrmAddEditProduct_Load;
            ((System.ComponentModel.ISupportInitialize)txtPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtProduct;
        private Label label2;
        private ComboBox cbxCategory;
        private NumericUpDown txtPrice;
        private Label label3;
        private Label label4;
        private NumericUpDown txtStock;
        private Button btnSave;
    }
}