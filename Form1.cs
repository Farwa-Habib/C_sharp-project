using Microsoft.Data.SqlClient;
using LabManagement.Patient;
using LabManagement.Patient.Services;
using System.Drawing.Text;
namespace Lab_app
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
    @"Data Source=DESKTOP-EATSUJ8;Initial Catalog=LabManagement;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        public Form1()
        {
            InitializeComponent();
            try
            {
                con.Open();
                MessageBox.Show("Database Connected Successfully!");
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
        PatientService service = new PatientService();
        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterPatient();
        }

        private void RegisterPatient()
        {
            int patientID, age;

            if (!int.TryParse(txtPatientID.Text, out patientID) ||
                !int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Please enter valid Patient ID and Age.");
                return;
            }

            try
            {
                PatientModel patient = new PatientModel(
                    patientID,
                    txtName.Text,
                    age,
                    cmbGender.Text,
                    txtPhone.Text,
                    txtEmail.Text,
                    txtReferredDoctor.Text,
                    txtMedicalHistory.Text,
                    txtComments.Text
                );

                bool result = service.AddPatient(patient);

                if (result)
                {
                    MessageBox.Show("Patient Registered Successfully!");
                }
                else
                {
                    MessageBox.Show("Patient could not be registered.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtPatientID_KeyDown(object sender, KeyEventArgs e)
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
                txtAge.Focus();
            }
        }

        private void txtAge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmbGender.Focus();
            }
        }
        private void txtGender_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPhone.Focus();
            }
        }

        private void txtPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
            }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtReferredDoctor.Focus();
            }
        }

        private void txtReferredDoctor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtMedicalHistory.Focus();
            }
        }

        private void txtMedicalHistory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtComments.Focus();
            }
        }
        private void txtComments_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnRegister.Focus();
            }
        }

        private void txtComments_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtAge.Clear();
            txtPatientID.Clear();
            txtEmail.Clear();
            txtReferredDoctor.Clear();
            txtMedicalHistory.Clear();
            txtPhone.Clear();
            cmbGender.Items.Clear();
            txtComments.Clear();


        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
