namespace Lab_app
{
    partial class BillManagementForm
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtBillID = new TextBox();
            txtPatientID = new TextBox();
            txtTestID = new TextBox();
            txtTotalAmount = new TextBox();
            btnAdd = new Button();
            btnView = new Button();
            btnDelete = new Button();
            dgvBills = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvBills).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(300, 25);
            label1.Name = "label1";
            label1.Size = new Size(359, 48);
            label1.TabIndex = 0;
            label1.Text = "BILL MANAGEMENT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(100, 110);
            label2.Name = "label2";
            label2.Size = new Size(74, 30);
            label2.TabIndex = 1;
            label2.Text = "Bill ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(100, 180);
            label3.Name = "label3";
            label3.Size = new Size(116, 30);
            label3.TabIndex = 2;
            label3.Text = "Patient ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(100, 250);
            label4.Name = "label4";
            label4.Size = new Size(84, 30);
            label4.TabIndex = 3;
            label4.Text = "Test ID";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.Location = new Point(100, 320);
            label5.Name = "label5";
            label5.Size = new Size(153, 30);
            label5.TabIndex = 4;
            label5.Text = "Total Amount";
            // 
            // txtBillID
            // 
            txtBillID.Location = new Point(260, 105);
            txtBillID.Name = "txtBillID";
            txtBillID.PlaceholderText = "Enter Bill ID";
            txtBillID.Size = new Size(300, 31);
            txtBillID.TabIndex = 5;
            // 
            // txtPatientID
            // 
            txtPatientID.Location = new Point(260, 175);
            txtPatientID.Name = "txtPatientID";
            txtPatientID.PlaceholderText = "Enter Patient ID";
            txtPatientID.Size = new Size(300, 31);
            txtPatientID.TabIndex = 6;
            // 
            // txtTestID
            // 
            txtTestID.Location = new Point(260, 245);
            txtTestID.Name = "txtTestID";
            txtTestID.PlaceholderText = "Enter Test Id";
            txtTestID.Size = new Size(300, 31);
            txtTestID.TabIndex = 7;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Location = new Point(260, 315);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.PlaceholderText = "Total";
            txtTotalAmount.Size = new Size(300, 31);
            txtTotalAmount.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.RoyalBlue;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(650, 105);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(160, 60);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add Bill";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkRed;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.White;
            btnView.Location = new Point(650, 175);
            btnView.Name = "btnView";
            btnView.Size = new Size(160, 60);
            btnView.TabIndex = 10;
            btnView.Text = "View Bills";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkGreen;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(650, 245);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(160, 60);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete Bill";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvBills
            // 
            dgvBills.AllowUserToAddRows = false;
            dgvBills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBills.Location = new Point(100, 400);
            dgvBills.MultiSelect = false;
            dgvBills.Name = "dgvBills";
            dgvBills.ReadOnly = true;
            dgvBills.RowHeadersWidth = 62;
            dgvBills.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBills.Size = new Size(800, 230);
            dgvBills.TabIndex = 12;
            // 
            // BillManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvBills);
            Controls.Add(btnDelete);
            Controls.Add(btnView);
            Controls.Add(btnAdd);
            Controls.Add(txtTotalAmount);
            Controls.Add(txtTestID);
            Controls.Add(txtPatientID);
            Controls.Add(txtBillID);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "BillManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bill Management";
            ((System.ComponentModel.ISupportInitialize)dgvBills).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBillID;
        private TextBox txtPatientID;
        private TextBox txtTestID;
        private TextBox txtTotalAmount;
        private Button btnAdd;
        private Button btnView;
        private Button btnDelete;
        private DataGridView dgvBills;
    }
}