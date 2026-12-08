namespace Lab_app
{
    partial class TechnicianDashboardForm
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
            btnPatient = new Button();
            btnTest = new Button();
            button3 = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateBlue;
            label1.Location = new Point(175, 36);
            label1.Name = "label1";
            label1.Size = new Size(612, 54);
            label1.TabIndex = 0;
            label1.Text = "LAB TECHNICIAN DASHBOARD";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPatient
            // 
            btnPatient.BackColor = Color.SteelBlue;
            btnPatient.Cursor = Cursors.Hand;
            btnPatient.FlatStyle = FlatStyle.Popup;
            btnPatient.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPatient.ForeColor = Color.White;
            btnPatient.Location = new Point(371, 118);
            btnPatient.Name = "btnPatient";
            btnPatient.Size = new Size(250, 60);
            btnPatient.TabIndex = 1;
            btnPatient.Text = "Patient Management";
            btnPatient.UseVisualStyleBackColor = false;
            btnPatient.Click += btnPatient_Click;
            // 
            // btnTest
            // 
            btnTest.BackColor = Color.SteelBlue;
            btnTest.Cursor = Cursors.Hand;
            btnTest.FlatStyle = FlatStyle.Popup;
            btnTest.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTest.ForeColor = Color.White;
            btnTest.Location = new Point(371, 185);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(250, 60);
            btnTest.TabIndex = 2;
            btnTest.Text = "Test Management";
            btnTest.UseVisualStyleBackColor = false;
            btnTest.Click += btnTest_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.SteelBlue;
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(371, 251);
            button3.Name = "button3";
            button3.Size = new Size(250, 60);
            button3.TabIndex = 3;
            button3.Text = "Bill Management";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.SteelBlue;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(371, 317);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(250, 60);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // TechnicianDashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(828, 594);
            Controls.Add(btnLogout);
            Controls.Add(button3);
            Controls.Add(btnTest);
            Controls.Add(btnPatient);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "TechnicianDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Technician Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label label1;
        private Button btnPatient;
        private Button btnTest;
        private Button button3;
        private Button btnLogout;
    }
}