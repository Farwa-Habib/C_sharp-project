namespace Lab_app
{
    partial class TestManagementForm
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
            txtTestID = new TextBox();
            txtTestName = new TextBox();
            txtDescription = new TextBox();
            txtPrice = new TextBox();
            btnAdd = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvTests = new DataGridView();
            label6 = new Label();
            label7 = new Label();
            txtPatientID = new TextBox();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTests).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(300, 25);
            label1.Name = "label1";
            label1.Size = new Size(412, 54);
            label1.TabIndex = 0;
            label1.Text = "TEST MANAGEMENT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(100, 100);
            label2.Name = "label2";
            label2.Size = new Size(92, 30);
            label2.TabIndex = 1;
            label2.Text = "TEST ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(100, 230);
            label3.Name = "label3";
            label3.Size = new Size(122, 30);
            label3.TabIndex = 2;
            label3.Text = "Test Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.Location = new Point(100, 295);
            label4.Name = "label4";
            label4.Size = new Size(132, 30);
            label4.TabIndex = 3;
            label4.Text = "Description";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(100, 360);
            label5.Name = "label5";
            label5.Size = new Size(65, 30);
            label5.TabIndex = 4;
            label5.Text = "Price";
            label5.Click += label5_Click;
            // 
            // txtTestID
            // 
            txtTestID.Location = new Point(260, 95);
            txtTestID.Name = "txtTestID";
            txtTestID.PlaceholderText = "Enter Test ID";
            txtTestID.Size = new Size(300, 31);
            txtTestID.TabIndex = 5;
            // 
            // txtTestName
            // 
            txtTestName.Location = new Point(260, 225);
            txtTestName.Name = "txtTestName";
            txtTestName.PlaceholderText = "Enter Test Name";
            txtTestName.Size = new Size(300, 31);
            txtTestName.TabIndex = 6;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(260, 290);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Enter Description";
            txtDescription.Size = new Size(300, 31);
            txtDescription.TabIndex = 7;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(260, 355);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "Enter Price";
            txtPrice.Size = new Size(300, 31);
            txtPrice.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkRed;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(650, 95);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 40);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add Test";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkGreen;
            btnView.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.White;
            btnView.Location = new Point(650, 160);
            btnView.Name = "btnView";
            btnView.Size = new Size(150, 40);
            btnView.TabIndex = 10;
            btnView.Text = "View All";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkGoldenrod;
            btnUpdate.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(650, 290);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 40);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update Test";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkBlue;
            btnDelete.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(650, 355);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 40);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete Test";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvTests
            // 
            dgvTests.AllowUserToAddRows = false;
            dgvTests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTests.Location = new Point(100, 410);
            dgvTests.Name = "dgvTests";
            dgvTests.ReadOnly = true;
            dgvTests.RowHeadersWidth = 62;
            dgvTests.Size = new Size(800, 200);
            dgvTests.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(142, 158);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 14;
            label6.Text = "label6";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(100, 165);
            label7.Name = "label7";
            label7.Size = new Size(116, 30);
            label7.TabIndex = 15;
            label7.Text = "Patient ID";
            // 
            // txtPatientID
            // 
            txtPatientID.Location = new Point(260, 160);
            txtPatientID.Name = "txtPatientID";
            txtPatientID.PlaceholderText = "Enter Patient ID";
            txtPatientID.Size = new Size(300, 31);
            txtPatientID.TabIndex = 16;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkViolet;
            btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(650, 225);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 40);
            btnSearch.TabIndex = 17;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // TestManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(978, 644);
            Controls.Add(btnSearch);
            Controls.Add(txtPatientID);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dgvTests);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnAdd);
            Controls.Add(txtPrice);
            Controls.Add(txtDescription);
            Controls.Add(txtTestName);
            Controls.Add(txtTestID);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "TestManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test Management";
            ((System.ComponentModel.ISupportInitialize)dgvTests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtTestID;
        private TextBox txtTestName;
        private TextBox txtDescription;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvTests;
        private Label label6;
        private Label label7;
        private TextBox txtPatientID;
        private Button btnSearch;
    }
}