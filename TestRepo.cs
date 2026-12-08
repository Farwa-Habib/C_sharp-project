using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace LabManagement.Test
{
    public class TestRepo
        {
            private readonly string filePath = "tests.txt";
        private readonly string connectionString =
   @"Data Source=DESKTOP-EATSUJ8;Initial Catalog=LabManagement;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public void SaveInFile(TestModel test)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Test(Test_ID, Patient_ID, TestName, Description, Price)
        VALUES(@Test_ID, @Patient_ID, @TestName, @Description, @Price)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Test_ID", test.GetTest_ID());
                cmd.Parameters.AddWithValue("@Patient_ID", test.GetPatient_ID());
                cmd.Parameters.AddWithValue("@TestName", test.GetTestName());
                cmd.Parameters.AddWithValue("@Description", test.GetDescription());
                cmd.Parameters.AddWithValue("@Price", test.GetPrice());

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveAllDataIntoFile(List<TestModel> tests)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (TestModel test in tests)
                {
                    string query = @"UPDATE Test
            SET Patient_ID = @Patient_ID,
                TestName = @TestName,
                Description = @Description,
                Price = @Price
            WHERE Test_ID = @Test_ID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Test_ID", test.GetTest_ID());
                    cmd.Parameters.AddWithValue("@Patient_ID", test.GetPatient_ID());
                    cmd.Parameters.AddWithValue("@TestName", test.GetTestName());
                    cmd.Parameters.AddWithValue("@Description", test.GetDescription());
                    cmd.Parameters.AddWithValue("@Price", test.GetPrice());

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public List<TestModel> GetTestsFromFile()
        {
            List<TestModel> tests = new List<TestModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Test";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TestModel test = new TestModel(
                    Convert.ToInt32(reader["Test_ID"]),
                    Convert.ToString(reader["Description"]),
                    Convert.ToInt32(reader["Patient_ID"]),
                    Convert.ToString(reader["TestName"]),
                    Convert.ToDecimal(reader["Price"])
);

                    tests.Add(test);
                }
            }

            return tests;
        }
        public void DeleteTest(int test_id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Test WHERE Test_ID = @Test_ID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Test_ID", test_id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
    }
