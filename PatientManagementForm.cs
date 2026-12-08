using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LabManagement.Patient;
using LabManagement.Patient.Repo;

namespace Lab_app
{
    public partial class PatientManagementForm : Form
    {
        PatientRepo repo = new PatientRepo();
        public PatientManagementForm()
        {
            InitializeComponent();
        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                List<PatientModel> patients = repo.GetAllPatients();

                DataTable table = new DataTable();

                table.Columns.Add("Patient ID");
                table.Columns.Add("Name");
                table.Columns.Add("Age");
                table.Columns.Add("Gender");
                table.Columns.Add("Phone");
                table.Columns.Add("Email");
                table.Columns.Add("Referred Doctor");

                foreach (PatientModel patient in patients)
                {
                    table.Rows.Add(
                        patient.GetPatient_ID(),
                        patient.GetName(),
                        patient.GetAge(),
                        patient.GetGender(),
                        patient.GetPhone(),
                        patient.GetEmail(),
                        patient.GetReferredDoctor()
                    );
                }

                dgvPatients.DataSource = table;

                MessageBox.Show("Total Patients: " + patients.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSearchID.Text == "")
                {
                    MessageBox.Show("Please Enter Patient ID");
                    return;
                }

                int id = Convert.ToInt32(txtSearchID.Text);

                List<PatientModel> patients = repo.GetAllPatients();

                DataTable table = new DataTable();

                table.Columns.Add("Patient ID");
                table.Columns.Add("Name");
                table.Columns.Add("Age");
                table.Columns.Add("Gender");
                table.Columns.Add("Phone");
                table.Columns.Add("Email");
                table.Columns.Add("Referred Doctor");

                foreach (PatientModel patient in patients)
                {
                    if (patient.GetPatient_ID() == id)
                    {
                        table.Rows.Add(
                            patient.GetPatient_ID(),
                            patient.GetName(),
                            patient.GetAge(),
                            patient.GetGender(),
                            patient.GetPhone(),
                            patient.GetEmail(),
                            patient.GetReferredDoctor()
                        );
                    }
                }

                dgvPatients.DataSource = table;

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("Patient Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please Select a Patient First!");
                return;
            }

            int id = Convert.ToInt32(
                dgvPatients.SelectedRows[0].Cells["Patient ID"].Value
            );

            List<PatientModel> patients = repo.GetAllPatients();

            PatientModel selectedPatient = new PatientModel();

            foreach (PatientModel p in patients)
            {
                if (p.GetPatient_ID() == id)
                {
                    selectedPatient = p;
                    break;
                }
            }
            if (selectedPatient != null)
            {
                UpdatePatientForm form = new UpdatePatientForm(selectedPatient);

                form.ShowDialog();

                btnView.PerformClick();
            }
            else
            {
                MessageBox.Show("Patient Not Found!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please Select a Patient!");
                return;
            }

            int id = Convert.ToInt32(
                dgvPatients.SelectedRows[0].Cells["Patient ID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.Yes)
            {
                bool deleted = repo.DeletePatient(id);

                if (deleted)
                {
                    MessageBox.Show("Patient Deleted Successfully!");
                    btnView.PerformClick();
                }
                else
                {
                    MessageBox.Show("Patient Not Found!");
                }
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           
        }
    }
}
