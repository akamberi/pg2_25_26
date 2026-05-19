namespace POS
{
    partial class FrmAddEditClient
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
            txtName = new TextBox();
            label2 = new Label();
            txtPhoneNo = new MaskedTextBox();
            label3 = new Label();
            btnSave = new Button();
            txtTotalSpent = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)txtTotalSpent).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 0;
            label1.Text = "Emri";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 32);
            txtName.Name = "txtName";
            txtName.Size = new Size(288, 27);
            txtName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 62);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 2;
            label2.Text = "Nurmi telefonit";
            // 
            // txtPhoneNo
            // 
            txtPhoneNo.Location = new Point(12, 85);
            txtPhoneNo.Mask = "+35560 0000 000";
            txtPhoneNo.Name = "txtPhoneNo";
            txtPhoneNo.Size = new Size(288, 27);
            txtPhoneNo.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 115);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 4;
            label3.Text = "Totali shpenzuar";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(111, 171);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 46);
            btnSave.TabIndex = 6;
            btnSave.Text = "Ruaj";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtTotalSpent
            // 
            txtTotalSpent.Location = new Point(12, 138);
            txtTotalSpent.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            txtTotalSpent.Name = "txtTotalSpent";
            txtTotalSpent.Size = new Size(288, 27);
            txtTotalSpent.TabIndex = 7;
            txtTotalSpent.TextAlign = HorizontalAlignment.Right;
            // 
            // FrmAddEditClient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(312, 226);
            Controls.Add(txtTotalSpent);
            Controls.Add(btnSave);
            Controls.Add(label3);
            Controls.Add(txtPhoneNo);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAddEditClient";
            Text = "Shto Klient - POS";
            Load += FrmAddEditClient_Load;
            ((System.ComponentModel.ISupportInitialize)txtTotalSpent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private Label label2;
        private MaskedTextBox txtPhoneNo;
        private Label label3;
        private Button btnSave;
        private NumericUpDown txtTotalSpent;
    }
}