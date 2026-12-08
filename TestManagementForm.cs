using LabManagement.Test;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab_app
{
    public partial class TestManagementForm : Form
    {
        public TestManagementForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                TestService service = new TestService();

                int testID = service.GetNextTestId();
                int patientID = Convert.ToInt32(txtPatientID.Text);

                TestModel test = new TestModel(
                    testID,
                    txtDescription.Text,
                    patientID,
                    txtTestName.Text,
                    Convert.ToDecimal(txtPrice.Text)
                );

                bool result = service.AddTest(test);

                if (result)
                {
                    MessageBox.Show("Test Added Successfully!");
                    txtTestID.Text = testID.ToString();
                }
                else
                {
                    MessageBox.Show("Patient ID does not exist!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                TestService service = new TestService();

                List<TestModel> tests = service.GetAllTests();

                DataTable table = new DataTable();

                table.Columns.Add("Test_ID");
                table.Columns.Add("Patient_ID");
                table.Columns.Add("TestName");
                table.Columns.Add("Description");
                table.Columns.Add("Price");

                foreach (TestModel test in tests)
                {
                    if (test.GetTestName().ToLower().Contains(txtTestName.Text.ToLower()))
                    {
                        table.Rows.Add(
                            test.GetTest_ID(),
                            test.GetPatient_ID(),
                            test.GetTestName(),
                            test.GetDescription(),
                            test.GetPrice()
                        );
                    }
                }

                dgvTests.DataSource = table;

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("No Test Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                TestService service = new TestService();

                List<TestModel> tests = service.GetAllTests();

                DataTable table = new DataTable();

                table.Columns.Add("Test_ID");
                table.Columns.Add("Patient_ID");
                table.Columns.Add("TestName");
                table.Columns.Add("Description");
                table.Columns.Add("Price");

                foreach (TestModel test in tests)
                {
                    table.Rows.Add(
                        test.GetTest_ID(),
                        test.GetPatient_ID(),
                        test.GetTestName(),
                        test.GetDescription(),
                        test.GetPrice()
                    );
                }

                dgvTests.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int testID = Convert.ToInt32(txtTestID.Text);

                TestModel updatedTest = new TestModel(
                    testID,
                    txtDescription.Text,
                    Convert.ToInt32(txtPatientID.Text),
                    txtTestName.Text,
                    Convert.ToDecimal(txtPrice.Text)
                );

                TestService service = new TestService();

                bool result = service.UpdateTest(testID, updatedTest);

                if (result)
                {
                    MessageBox.Show("Test Updated Successfully!");
                }
                else
                {
                    MessageBox.Show("Test Not Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int testID = Convert.ToInt32(txtTestID.Text);

                DialogResult result = MessageBox.Show(
              "Are you sure you want to delete this test?",
              "Confirm Delete",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question
          );

                if (result == DialogResult.Yes)
                {
                    TestService service = new TestService();

                    bool deleted = service.DeleteTest(testID);

                    if (deleted)
                    {
                        MessageBox.Show("Test Deleted Successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Test Not Found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
    
