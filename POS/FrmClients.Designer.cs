namespace POS
{
    partial class FrmClients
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
            dgClients = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgClients).BeginInit();
            SuspendLayout();
            // 
            // dgClients
            // 
            dgClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgClients.Location = new Point(12, 66);
            dgClients.Name = "dgClients";
            dgClients.RowHeadersWidth = 51;
            dgClients.Size = new Size(776, 372);
            dgClients.TabIndex = 0;
            dgClients.SelectionChanged += dgClients_SelectionChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 48);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Shto";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Enabled = false;
            btnEdit.Location = new Point(112, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 48);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Modifiko";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(212, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 48);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Fshij";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // FrmClients
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgClients);
            Name = "FrmClients";
            Text = "Klientet - POS";
            Load += FrmClients_Load;
            ((System.ComponentModel.ISupportInitialize)dgClients).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgClients;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
    }
}