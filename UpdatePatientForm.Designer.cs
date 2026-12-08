namespace Lab_app
{
    partial class UpdatePatientForm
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
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtPatientID = new TextBox();
            txtName = new TextBox();
            txtAge = new TextBox();
            txtGender = new TextBox();
            txtEmail = new TextBox();
            txtReferredDoctor = new TextBox();
            txtMedicalHistory = new TextBox();
            txtComments = new TextBox();
            txtPhone = new TextBox();
            btnSave = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(200, 25);
            label1.Name = "label1";
            label1.Size = new Size(436, 48);
            label1.TabIndex = 0;
            label1.Text = "UPDATE PATIENT DETAIL";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(100, 110);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 1;
            label2.Text = "Patient ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(100, 165);
            label3.Name = "label3";
            label3.Size = new Size(128, 25);
            label3.TabIndex = 2;
            label3.Text = "Patient Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(100, 220);
            label4.Name = "label4";
            label4.Size = new Size(46, 25);
            label4.TabIndex = 3;
            label4.Text = "Age";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(100, 275);
            label5.Name = "label5";
            label5.Size = new Size(74, 25);
            label5.TabIndex = 4;
            label5.Text = "Gender";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(100, 330);
            label6.Name = "label6";
            label6.Size = new Size(66, 25);
            label6.TabIndex = 5;
            label6.Text = "Phone";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(100, 385);
            label7.Name = "label7";
            label7.Size = new Size(58, 25);
            label7.TabIndex = 6;
            label7.Text = "Email";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(100, 440);
            label8.Name = "label8";
            label8.Size = new Size(149, 25);
            label8.TabIndex = 7;
            label8.Text = "Referred Doctor";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.Location = new Point(100, 495);
            label9.Name = "label9";
            label9.Size = new Size(147, 25);
            label9.TabIndex = 8;
            label9.Text = "Medical History";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.Location = new Point(100, 550);
            label10.Name = "label10";
            label10.Size = new Size(102, 25);
            label10.TabIndex = 9;
            label10.Text = "Comments";
            // 
            // txtPatientID
            // 
            txtPatientID.Location = new Point(300, 105);
            txtPatientID.Name = "txtPatientID";
            txtPatientID.PlaceholderText = "Enter Patient ID";
            txtPatientID.Size = new Size(400, 31);
            txtPatientID.TabIndex = 10;
            txtPatientID.KeyDown += txtPatientID_KeyDown;
            // 
            // txtName
            // 
            txtName.Location = new Point(300, 160);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter Name";
            txtName.Size = new Size(400, 31);
            txtName.TabIndex = 11;
            txtName.KeyDown += txtName_KeyDown;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(300, 215);
            txtAge.Name = "txtAge";
            txtAge.PlaceholderText = "Enter Age";
            txtAge.Size = new Size(400, 31);
            txtAge.TabIndex = 12;
            txtAge.KeyDown += txtAge_KeyDown;
            // 
            // txtGender
            // 
            txtGender.Location = new Point(300, 270);
            txtGender.Name = "txtGender";
            txtGender.PlaceholderText = "Enter Gender";
            txtGender.Size = new Size(400, 31);
            txtGender.TabIndex = 13;
            txtGender.KeyDown += txtGender_KeyDown;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(300, 380);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter Email";
            txtEmail.Size = new Size(400, 31);
            txtEmail.TabIndex = 14;
            txtEmail.TextChanged += txtEmail_TextChanged;
            txtEmail.KeyDown += txtEmail_KeyDown;
            // 
            // txtReferredDoctor
            // 
            txtReferredDoctor.Location = new Point(300, 435);
            txtReferredDoctor.Name = "txtReferredDoctor";
            txtReferredDoctor.PlaceholderText = "Enter Referred Doctor";
            txtReferredDoctor.Size = new Size(400, 31);
            txtReferredDoctor.TabIndex = 15;
            txtReferredDoctor.KeyDown += txtReferredDoctor_KeyDown;
            // 
            // txtMedicalHistory
            // 
            txtMedicalHistory.Location = new Point(300, 490);
            txtMedicalHistory.Name = "txtMedicalHistory";
            txtMedicalHistory.PlaceholderText = "Enter Medical History";
            txtMedicalHistory.Size = new Size(400, 31);
            txtMedicalHistory.TabIndex = 16;
            txtMedicalHistory.KeyDown += txtMedicalHistory_KeyDown;
            // 
            // txtComments
            // 
            txtComments.Location = new Point(300, 545);
            txtComments.Name = "txtComments";
            txtComments.PlaceholderText = "Enter comment";
            txtComments.Size = new Size(400, 31);
            txtComments.TabIndex = 17;
            txtComments.KeyDown += txtComments_KeyDown;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(300, 325);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "Enter Phone";
            txtPhone.Size = new Size(400, 31);
            txtPhone.TabIndex = 18;
            txtPhone.KeyDown += txtPhone_KeyDown;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(500, 582);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(200, 50);
            btnSave.TabIndex = 19;
            btnSave.Text = "Save Changes";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkBlue;
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(500, 638);
            button1.Name = "button1";
            button1.Size = new Size(200, 44);
            button1.TabIndex = 20;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // UpdatePatientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(878, 694);
            Controls.Add(button1);
            Controls.Add(btnSave);
            Controls.Add(txtPhone);
            Controls.Add(txtComments);
            Controls.Add(txtMedicalHistory);
            Controls.Add(txtReferredDoctor);
            Controls.Add(txtEmail);
            Controls.Add(txtGender);
            Controls.Add(txtAge);
            Controls.Add(txtName);
            Controls.Add(txtPatientID);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UpdatePatientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Update Patient";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtPatientID;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtGender;
        private TextBox txtEmail;
        private TextBox txtReferredDoctor;
        private TextBox txtMedicalHistory;
        private TextBox txtComments;
        private TextBox txtPhone;
        private Button btnSave;
        private Button button1;
    }
}