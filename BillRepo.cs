using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace LabManagement.Bill.Repo
{
    public class BillRepo
    {
        private string connectionString =
        @"Data Source=DESKTOP-EATSUJ8;Initial Catalog=LabManagement;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public int SaveInFile(BillModel bill)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Bill
        (Bill_ID, Patient_ID, PatientName, TotalAmount)
        VALUES
        (@Bill_ID, @Patient_ID, @PatientName, @TotalAmount)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Bill_ID", bill.GetBill_ID());
                cmd.Parameters.AddWithValue("@Patient_ID", bill.GetPatient_ID());
                cmd.Parameters.AddWithValue("@PatientName", bill.GetPatientName());
                cmd.Parameters.AddWithValue("@TotalAmount", bill.GetTotalAmount());

                con.Open();

                cmd.ExecuteNonQuery();

                return bill.GetBill_ID();
            }
        }

        public List<string> GetAllBillsFromFile()
        {
            List<string> bills = new List<string>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Bill";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bills.Add(
                        reader["Bill_ID"] + "," +
                        reader["Patient_ID"] + "," +
                        reader["PatientName"] + "," +
                        reader["TotalAmount"]
                    );
                }
            }

            return bills;
        }
        public int GetNextBillID()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT ISNULL(MAX(Bill_ID), 0) + 1 FROM Bill";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public void DeleteBill(int billID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Bill WHERE Bill_ID = @Bill_ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Bill_ID", billID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}