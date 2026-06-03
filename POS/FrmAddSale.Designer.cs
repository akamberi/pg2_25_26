namespace POS
{
    partial class FrmAddSale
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
            dgSaleItems = new DataGridView();
            label1 = new Label();
            txtTotalAmount = new TextBox();
            txtPaidAmount = new TextBox();
            label2 = new Label();
            txtRest = new TextBox();
            label3 = new Label();
            cbProducts = new ComboBox();
            cbClients = new ComboBox();
            label4 = new Label();
            btnSave = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)dgSaleItems).BeginInit();
            SuspendLayout();
            // 
            // dgSaleItems
            // 
            dgSaleItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgSaleItems.Location = new Point(626, 12);
            dgSaleItems.Name = "dgSaleItems";
            dgSaleItems.RowHeadersWidth = 51;
            dgSaleItems.Size = new Size(692, 549);
            dgSaleItems.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(930, 571);
            label1.Name = "label1";
            label1.Size = new Size(109, 46);
            label1.TabIndex = 1;
            label1.Text = "Totali";
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Enabled = false;
            txtTotalAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            txtTotalAmount.Location = new Point(1111, 570);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(207, 52);
            txtTotalAmount.TabIndex = 2;
            txtTotalAmount.TextAlign = HorizontalAlignment.Right;
            // 
            // txtPaidAmount
            // 
            txtPaidAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            txtPaidAmount.Location = new Point(1111, 628);
            txtPaidAmount.Name = "txtPaidAmount";
            txtPaidAmount.Size = new Size(207, 52);
            txtPaidAmount.TabIndex = 4;
            txtPaidAmount.TextAlign = HorizontalAlignment.Right;
            txtPaidAmount.KeyUp += txtPaidAmount_KeyUp;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label2.Location = new Point(930, 629);
            label2.Name = "label2";
            label2.Size = new Size(132, 46);
            label2.TabIndex = 3;
            label2.Text = "Paguar";
            // 
            // txtRest
            // 
            txtRest.Enabled = false;
            txtRest.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            txtRest.Location = new Point(1111, 687);
            txtRest.Name = "txtRest";
            txtRest.Size = new Size(207, 52);
            txtRest.TabIndex = 6;
            txtRest.TextAlign = HorizontalAlignment.Right;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label3.Location = new Point(930, 688);
            label3.Name = "label3";
            label3.Size = new Size(123, 46);
            label3.TabIndex = 5;
            label3.Text = "Kusuri";
            // 
            // cbProducts
            // 
            cbProducts.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cbProducts.FormattingEnabled = true;
            cbProducts.Location = new Point(12, 12);
            cbProducts.Name = "cbProducts";
            cbProducts.Size = new Size(608, 53);
            cbProducts.TabIndex = 7;
            cbProducts.SelectedValueChanged += cbProducts_SelectedValueChanged;
            // 
            // cbClients
            // 
            cbClients.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cbClients.FormattingEnabled = true;
            cbClients.Location = new Point(12, 195);
            cbClients.Name = "cbClients";
            cbClients.Size = new Size(608, 53);
            cbClients.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label4.Location = new Point(12, 146);
            label4.Name = "label4";
            label4.Size = new Size(124, 46);
            label4.TabIndex = 9;
            label4.Text = "Klienti";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnSave.Location = new Point(626, 571);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(298, 163);
            btnSave.TabIndex = 10;
            btnSave.Text = "Ruaj";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // FrmAddSale
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1330, 751);
            Controls.Add(btnSave);
            Controls.Add(label4);
            Controls.Add(cbClients);
            Controls.Add(cbProducts);
            Controls.Add(txtRest);
            Controls.Add(label3);
            Controls.Add(txtPaidAmount);
            Controls.Add(label2);
            Controls.Add(txtTotalAmount);
            Controls.Add(label1);
            Controls.Add(dgSaleItems);
            Name = "FrmAddSale";
            Text = "Shto shitje - POS";
            Load += FrmAddSale_Load;
            ((System.ComponentModel.ISupportInitialize)dgSaleItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgSaleItems;
        private Label label1;
        private TextBox txtTotalAmount;
        private TextBox txtPaidAmount;
        private Label label2;
        private TextBox txtRest;
        private Label label3;
        private ComboBox cbProducts;
        private ComboBox cbClients;
        private Label label4;
        private Button btnSave;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}