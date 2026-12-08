using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab_app
{
    public partial class TechnicianDashboardForm : Form
    {
        public TechnicianDashboardForm()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BillManagementForm form = new BillManagementForm();
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LabTechnicianForm login = new LabTechnicianForm();
            login.Show();
            this.Close();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            PatientManagementForm patientForm = new PatientManagementForm();

            patientForm.Show();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            TestManagementForm form = new TestManagementForm();
            form.ShowDialog();
        }
    }
}
