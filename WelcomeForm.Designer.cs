namespace Lab_app
{
    partial class WelcomeForm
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
            btnTechnician = new Button();
            button3 = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(150, 100);
            label1.Name = "label1";
            label1.Size = new Size(619, 60);
            label1.TabIndex = 0;
            label1.Text = "LAB MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPatient
            // 
            btnPatient.BackColor = Color.Brown;
            btnPatient.FlatStyle = FlatStyle.Popup;
            btnPatient.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPatient.ForeColor = SystemColors.ButtonHighlight;
            btnPatient.Location = new Point(130, 260);
            btnPatient.Name = "btnPatient";
            btnPatient.RightToLeft = RightToLeft.Yes;
            btnPatient.Size = new Size(200, 97);
            btnPatient.TabIndex = 1;
            btnPatient.Text = "Patient Portal";
            btnPatient.UseVisualStyleBackColor = false;
            btnPatient.Click += btnPatient_Click;
            // 
            // btnTechnician
            // 
            btnTechnician.BackColor = Color.DarkGreen;
            btnTechnician.FlatStyle = FlatStyle.Popup;
            btnTechnician.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTechnician.ForeColor = SystemColors.ButtonHighlight;
            btnTechnician.Location = new Point(373, 260);
            btnTechnician.Name = "btnTechnician";
            btnTechnician.Size = new Size(200, 97);
            btnTechnician.TabIndex = 2;
            btnTechnician.Text = "Lab Technician Portal";
            btnTechnician.UseVisualStyleBackColor = false;
            btnTechnician.Click += btnTechnician_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkBlue;
            button3.Location = new Point(613, 307);
            button3.Name = "button3";
            button3.Size = new Size(0, 0);
            button3.TabIndex = 3;
            button3.Text = "Close";
            button3.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.RoyalBlue;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ButtonHighlight;
            btnClose.Location = new Point(613, 260);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(200, 97);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 544);
            Controls.Add(btnClose);
            Controls.Add(button3);
            Controls.Add(btnTechnician);
            Controls.Add(btnPatient);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab Management System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnPatient;
        private Button btnTechnician;
        private Button button3;
        private Button btnClose;
    }
}