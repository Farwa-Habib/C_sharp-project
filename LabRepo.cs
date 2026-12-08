using Microsoft.Data.SqlClient;
using LabManagement.LabTechnician;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabManagement.LabTech.Repo
{
    public class LabTechnicianRepo
    {
            private readonly string filePath = "technicians.txt";
        private string connectionString = @"Data Source=DESKTOP-EATSUJ8;Initial Catalog=LabManagement;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public bool RegisterTechnician(LabTechnicianModel technician)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO LabTechnician
        (Technician_ID, Name, Password)
        VALUES
        (@ID, @Name, @Password)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", technician.GetTechnician_ID());
                    cmd.Parameters.AddWithValue("@Name", technician.GetName());
                    cmd.Parameters.AddWithValue("@Password", technician.GetPassword());

                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool Login(int technician_id, string password)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT COUNT(*) FROM LabTechnician
                         WHERE Technician_ID = @ID
                         AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", technician_id);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }

        public void SaveInFile(LabTechnicianModel technician)
            {
                using (StreamWriter stream = new StreamWriter(filePath, true))
                {
                    stream.WriteLine(
                        $"{technician.GetTechnician_ID()}," +
                        $"{technician.GetName()}," +
                        $"{technician.GetPassword()}"
                    );
                }
            }

            public List<LabTechnicianModel> GetTechniciansFromFile()
            {
                List<LabTechnicianModel> technicians =new List<LabTechnicianModel>();

                if (!File.Exists(filePath))
                {

                    return technicians;
                
                }

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(',');

                        if (parts.Length == 3)
                        {
                            LabTechnicianModel technician =new LabTechnicianModel(int.Parse(parts[0]),
                                    parts[1],parts[2]);

                            technicians.Add(technician);
                        }
                    }
                }

                return technicians;
            }
        }
    }
