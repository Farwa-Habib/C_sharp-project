using LabManagement.Bill;
using LabManagement.Bill.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab_app
{
    public partial class BillManagementForm : Form
    {
        public BillManagementForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int patientID = Convert.ToInt32(txtPatientID.Text);

                BillService service = new BillService();

                BillModel bill = service.GenerateBill(patientID);

                if (bill == null)
                {
                    MessageBox.Show("Patient not found or no tests registered!");
                    return;
                }

                txtBillID.Text = bill.GetBill_ID().ToString();
                txtTotalAmount.Text = bill.GetTotalAmount().ToString();

                MessageBox.Show("Bill Generated Successfully!");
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
                BillService service = new BillService();

                List<string> bills = service.GetAllBills();

                DataTable table = new DataTable();

                table.Columns.Add("Bill_ID");
                table.Columns.Add("Patient_ID");
                table.Columns.Add("PatientName");
                table.Columns.Add("TotalAmount");

                foreach (string bill in bills)
                {
                    table.Rows.Add(bill.Split(','));
                }

                dgvBills.DataSource = table;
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
                int billID = Convert.ToInt32(txtBillID.Text);

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this bill?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    BillService service = new BillService();
                    service.DeleteBill(billID);

                    MessageBox.Show("Bill Deleted Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
