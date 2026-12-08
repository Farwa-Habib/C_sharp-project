using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LabManagement.LabTechnician;
using LabManagement.LabTechnician.Services;

namespace Lab_app
{
    public partial class LabTechnicianForm : Form
    {
        LabTechnicianService service = new LabTechnicianService();
        public LabTechnicianForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void LabTechnicianForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtTechnicianID.Text == "" ||
        txtName.Text == "" ||
        txtPassword.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                int id = Convert.ToInt32(txtTechnicianID.Text);

                string name = txtName.Text;
                string password = txtPassword.Text;

                LabTechnicianModel technician =
                    new LabTechnicianModel(id, name, password);

                bool result = service.RegisterTechnician(technician);

                if (result == true)
                {
                    MessageBox.Show("Technician Registered Successfully");
                }
                else
                {
                    MessageBox.Show("Registration Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration Error: " + ex.Message);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtTechnicianID.Text);

            string password = txtPassword.Text;

            bool result = service.Login(id, password);

            if (result == true)
            {
                MessageBox.Show("Login Successful");
                TechnicianDashboardForm dashboard = new TechnicianDashboardForm();
                MessageBox.Show("Opening Dashboard");
                this.Hide();
                dashboard.ShowDialog();
                this.Show();

            }
            else
            {
                MessageBox.Show("Invalid Technician ID or Password");
            }
        }

        private void txtTechnicianID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtName.Focus();
            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
           if (e.KeyCode == Keys.Enter)
            {
               btnLogin.PerformClick();
            }
       }
    }
}
