using Lab_app;

Application.Run(new Form1());
namespace Lab_app
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtComments = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtPatientID = new TextBox();
            txtName = new TextBox();
            txtAge = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtReferredDoctor = new TextBox();
            txtMedicalHistory = new TextBox();
            btnRegister = new Button();
            cmbGender = new ComboBox();
            label10 = new Label();
            button1 = new Button();
            btnexit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 70);
            label1.Name = "label1";
            label1.Size = new Size(78, 22);
            label1.TabIndex = 0;
            label1.Text = "Patient ID";
            label1.Click += label1_Click;
            // 
            // txtComments
            // 
            txtComments.Location = new Point(198, 475);
            txtComments.Name = "txtComments";
            txtComments.PlaceholderText = "Enter Comment";
            txtComments.Size = new Size(315, 28);
            txtComments.TabIndex = 1;
            txtComments.TextChanged += txtComments_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 119);
            label2.Name = "label2";
            label2.Size = new Size(106, 22);
            label2.TabIndex = 2;
            label2.Text = "Patient Name ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 167);
            label3.Name = "label3";
            label3.Size = new Size(38, 22);
            label3.TabIndex = 3;
            label3.Text = "Age";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(54, 216);
            label4.Name = "label4";
            label4.Size = new Size(61, 22);
            label4.TabIndex = 4;
            label4.Text = "Gender";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(54, 264);
            label5.Name = "label5";
            label5.Size = new Size(55, 22);
            label5.TabIndex = 5;
            label5.Text = "Phone";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(54, 312);
            label6.Name = "label6";
            label6.Size = new Size(48, 22);
            label6.TabIndex = 6;
            label6.Text = "Email";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(54, 361);
            label7.Name = "label7";
            label7.Size = new Size(124, 22);
            label7.TabIndex = 7;
            label7.Text = "Referred Doctor";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(54, 409);
            label8.Name = "label8";
            label8.Size = new Size(119, 22);
            label8.TabIndex = 8;
            label8.Text = "Medical History";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(54, 480);
            label9.Name = "label9";
            label9.Size = new Size(84, 22);
            label9.TabIndex = 9;
            label9.Text = "Comments";
            // 
            // txtPatientID
            // 
            txtPatientID.Location = new Point(198, 66);
            txtPatientID.Name = "txtPatientID";
            txtPatientID.PlaceholderText = "Enter Patient Id";
            txtPatientID.Size = new Size(315, 28);
            txtPatientID.TabIndex = 10;
            txtPatientID.KeyDown += txtPatientID_KeyDown;
            // 
            // txtName
            // 
            txtName.Location = new Point(198, 119);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter Patient Name";
            txtName.Size = new Size(315, 28);
            txtName.TabIndex = 11;
            txtName.KeyDown += txtName_KeyDown;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(198, 163);
            txtAge.Name = "txtAge";
            txtAge.PlaceholderText = "Enter Age";
            txtAge.Size = new Size(315, 28);
            txtAge.TabIndex = 12;
            txtAge.KeyDown += txtAge_KeyDown;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(198, 260);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "Enter Phone";
            txtPhone.Size = new Size(315, 28);
            txtPhone.TabIndex = 14;
            txtPhone.KeyDown += txtPhone_KeyDown;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(198, 308);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter Email";
            txtEmail.Size = new Size(315, 28);
            txtEmail.TabIndex = 15;
            txtEmail.KeyDown += txtEmail_KeyDown;
            // 
            // txtReferredDoctor
            // 
            txtReferredDoctor.Location = new Point(198, 356);
            txtReferredDoctor.Name = "txtReferredDoctor";
            txtReferredDoctor.PlaceholderText = "Enter  doctor";
            txtReferredDoctor.Size = new Size(315, 28);
            txtReferredDoctor.TabIndex = 16;
            txtReferredDoctor.KeyDown += txtReferredDoctor_KeyDown;
            // 
            // txtMedicalHistory
            // 
            txtMedicalHistory.Location = new Point(198, 405);
            txtMedicalHistory.Name = "txtMedicalHistory";
            txtMedicalHistory.PlaceholderText = "Enter Medical History (if any)";
            txtMedicalHistory.Size = new Size(315, 28);
            txtMedicalHistory.TabIndex = 17;
            txtMedicalHistory.KeyDown += txtMedicalHistory_KeyDown;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.RoyalBlue;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(469, 509);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(162, 35);
            btnRegister.TabIndex = 18;
            btnRegister.Text = "Register Patient";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "other" });
            cmbGender.Location = new Point(198, 213);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(315, 30);
            cmbGender.TabIndex = 19;
            cmbGender.Text = "Select gender";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkBlue;
            label10.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(100, 9);
            label10.Name = "label10";
            label10.Size = new Size(487, 43);
            label10.TabIndex = 20;
            label10.Text = "Patient Registeration Portal";
            // 
            // button1
            // 
            button1.BackColor = Color.RoyalBlue;
            button1.ForeColor = Color.White;
            button1.Location = new Point(86, 523);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 21;
            button1.Text = "Clear All";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnexit
            // 
            btnexit.BackColor = Color.RoyalBlue;
            btnexit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnexit.ForeColor = SystemColors.Window;
            btnexit.Location = new Point(469, 550);
            btnexit.Name = "btnexit";
            btnexit.Size = new Size(156, 34);
            btnexit.TabIndex = 22;
            btnexit.Text = "Back";
            btnexit.UseVisualStyleBackColor = false;
            btnexit.Click += btnexit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(700, 580);
            Controls.Add(btnexit);
            Controls.Add(button1);
            Controls.Add(label10);
            Controls.Add(cmbGender);
            Controls.Add(btnRegister);
            Controls.Add(txtMedicalHistory);
            Controls.Add(txtReferredDoctor);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtAge);
            Controls.Add(txtName);
            Controls.Add(txtPatientID);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtComments);
            Controls.Add(label1);
            Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion


        private Label label1;
        private TextBox txtComments;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtPatientID;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtReferredDoctor;
        private TextBox txtMedicalHistory;
        private Button btnRegister;
        private ComboBox cmbGender;
        private Label label10;
        private Button button1;
        private Button btnexit;
    }
}
