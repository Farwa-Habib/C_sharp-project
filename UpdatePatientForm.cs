using LabManagement.Patient;
using LabManagement.Patient.Repo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab_app
{
    public partial class UpdatePatientForm : Form
    {
        private PatientModel selectedPatient;
        public UpdatePatientForm(PatientModel patient)
        {
            InitializeComponent();
            selectedPatient = patient;

            txtPatientID.Text = patient.GetPatient_ID().ToString();
            txtName.Text = patient.GetName();
            txtAge.Text = patient.GetAge().ToString();
            txtGender.Text = patient.GetGender();
            txtPhone.Text = patient.GetPhone();
            txtEmail.Text = patient.GetEmail();
            txtReferredDoctor.Text = patient.GetReferredDoctor();
            txtMedicalHistory.Text = patient.GetMedicalHistory();
            txtComments.Text = patient.GetComments();

            txtPatientID.ReadOnly = true;
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                PatientModel patient = new PatientModel(
                    Convert.ToInt32(txtPatientID.Text),
                    txtName.Text,
                    Convert.ToInt32(txtAge.Text),
                    txtGender.Text,
                    txtPhone.Text,
                    txtEmail.Text,
                    txtReferredDoctor.Text,
                    txtMedicalHistory.Text,
                    txtComments.Text
                );

                PatientRepo repo = new PatientRepo();

                bool result = repo.UpdatePatient(patient);

                if (result)
                {
                    MessageBox.Show("Patient Updated Successfully!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Patient Not Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtPatientID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtName.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAge.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtAge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtGender.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtGender_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPhone.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtReferredDoctor.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtReferredDoctor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtMedicalHistory.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtMedicalHistory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtComments.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtComments_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
