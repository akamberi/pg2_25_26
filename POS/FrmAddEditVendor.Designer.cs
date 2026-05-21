namespace POS
{
    partial class FrmAddEditVendor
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
            txtTotalSpent = new NumericUpDown();
            btnSave = new Button();
            label3 = new Label();
            txtPhoneNo = new MaskedTextBox();
            label2 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)txtTotalSpent).BeginInit();
            SuspendLayout();
            // 
            // txtTotalSpent
            // 
            txtTotalSpent.Location = new Point(12, 133);
            txtTotalSpent.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            txtTotalSpent.Name = "txtTotalSpent";
            txtTotalSpent.Size = new Size(288, 27);
            txtTotalSpent.TabIndex = 14;
            txtTotalSpent.TextAlign = HorizontalAlignment.Right;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(111, 166);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 46);
            btnSave.TabIndex = 13;
            btnSave.Text = "Ruaj";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 110);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 12;
            label3.Text = "Totali shpenzuar";
            // 
            // txtPhoneNo
            // 
            txtPhoneNo.Location = new Point(12, 80);
            txtPhoneNo.Mask = "+35560 0000 000";
            txtPhoneNo.Name = "txtPhoneNo";
            txtPhoneNo.Size = new Size(288, 27);
            txtPhoneNo.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 10;
            label2.Text = "Nurmi telefonit";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 27);
            txtName.Name = "txtName";
            txtName.Size = new Size(288, 27);
            txtName.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 4);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 8;
            label1.Text = "Emri";
            // 
            // FrmAddEditVendor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(308, 225);
            Controls.Add(txtTotalSpent);
            Controls.Add(btnSave);
            Controls.Add(label3);
            Controls.Add(txtPhoneNo);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAddEditVendor";
            Text = "Shto Furnitor - POS";
            ((System.ComponentModel.ISupportInitialize)txtTotalSpent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown txtTotalSpent;
        private Button btnSave;
        private Label label3;
        private MaskedTextBox txtPhoneNo;
        private Label label2;
        private TextBox txtName;
        private Label label1;
    }
}