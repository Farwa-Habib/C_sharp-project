using Microsoft.Data.SqlClient;
using LabManagement.Patient;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LabManagement.Patient.Repo
{
    public class PatientRepo
    {
        private readonly string filePath = "patients.txt";
        private string connectionString =
    @"Data Source=DESKTOP-EATSUJ8;Initial Catalog=LabManagement;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public PatientRepo()
        {
        }

        public bool AddPatient(PatientModel patient)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Patient
        (Patient_ID, Name, Age, Gender, Phone, Email,
         ReferredDoctor, MedicalHistory, Comments)
        VALUES
        (@Patient_ID, @Name, @Age, @Gender, @Phone, @Email,
         @ReferredDoctor, @MedicalHistory, @Comments)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Patient_ID", patient.GetPatient_ID());
                    cmd.Parameters.AddWithValue("@Name", patient.GetName());
                    cmd.Parameters.AddWithValue("@Age", patient.GetAge());
                    cmd.Parameters.AddWithValue("@Gender", patient.GetGender());
                    cmd.Parameters.AddWithValue("@Phone", patient.GetPhone());
                    cmd.Parameters.AddWithValue("@Email", patient.GetEmail());
                    cmd.Parameters.AddWithValue("@ReferredDoctor", patient.GetReferredDoctor());
                    cmd.Parameters.AddWithValue("@MedicalHistory", patient.GetMedicalHistory());
                    cmd.Parameters.AddWithValue("@Comments", patient.GetComments());

                    con.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public List<PatientModel> GetAllPatients()
        {
            List<PatientModel> patients = new List<PatientModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Patient";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PatientModel patient = new PatientModel(
                                Convert.ToInt32(reader["Patient_ID"]),
                                Convert.ToString(reader["Name"]),
                                Convert.ToInt32(reader["Age"]),
                                Convert.ToString(reader["Gender"]),
                                Convert.ToString(reader["Phone"]),
                                Convert.ToString(reader["Email"]),
                                Convert.ToString(reader["ReferredDoctor"]),
                                Convert.ToString(reader["Medicalhistory"]),
                                Convert.ToString(reader["Comments"])
                            );

                            patients.Add(patient);
                        }
                    }
                }
            }

            return patients;
        }
        public bool UpdatePatient(PatientModel patient)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Patient SET
                         Name = @Name,
                         Age = @Age,
                         Gender = @Gender,
                         Phone = @Phone,
                         Email = @Email,
                         ReferredDoctor = @ReferredDoctor,
                         MedicalHistory = @MedicalHistory,
                         Comments = @Comments
                         WHERE Patient_ID = @Patient_ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Patient_ID", patient.GetPatient_ID());
                    cmd.Parameters.AddWithValue("@Name", patient.GetName());
                    cmd.Parameters.AddWithValue("@Age", patient.GetAge());
                    cmd.Parameters.AddWithValue("@Gender", patient.GetGender());
                    cmd.Parameters.AddWithValue("@Phone", patient.GetPhone());
                    cmd.Parameters.AddWithValue("@Email", patient.GetEmail());
                    cmd.Parameters.AddWithValue("@ReferredDoctor", patient.GetReferredDoctor());
                    cmd.Parameters.AddWithValue("@MedicalHistory", patient.GetMedicalHistory());
                    cmd.Parameters.AddWithValue("@Comments", patient.GetComments());

                    con.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool DeletePatient(int patientID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Patient WHERE Patient_ID = @Patient_ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Patient_ID", patientID);

                    con.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public void SaveInFile(PatientModel patient)
        {
            using (StreamWriter stream = new StreamWriter(filePath, true))
            {
                stream.WriteLine(
                    $"{patient.GetPatient_ID()}," +
                    $"{patient.GetName()}," +
                    $"{patient.GetAge()}," +
                    $"{patient.GetGender()}," +
                    $"{patient.GetPhone()}," +
                    $"{patient.GetEmail()}," +
                    $"{patient.GetReferredDoctor()}," +
                    $"{patient.GetMedicalHistory()}," +
                    $"{patient.GetComments()}"
                );
            }
        }

        public void SaveAllDataIntoFile(List<PatientModel> patients)
        {
            File.WriteAllText(filePath, string.Empty);

            foreach (PatientModel patient in patients)
            {
                SaveInFile(patient);
            }
        }

        public List<PatientModel> GetPatientsFromFile()
        {
            List<PatientModel> patients = new List<PatientModel>();

            if (!File.Exists(filePath))
            {
                return patients;
            }

            using (StreamReader stream = new StreamReader(filePath))
            {
                string line="";

                while ((line = stream.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length == 9)
                    {
                        int patient_id = int.Parse(parts[0]);
                        string name = parts[1];
                        int age = int.Parse(parts[2]);
                        string gender = parts[3];
                        string phone = parts[4];
                        string email = parts[5];
                        string referreddoctor = parts[6];
                        string medicalhistory = parts[7];
                        string comments = parts[8];

                        PatientModel patient = new PatientModel(patient_id, name, age, gender, phone,
                            email, referreddoctor, medicalhistory, comments );

                        patients.Add(patient);
                    }
                }
            }

            return patients;
        }
    }
}
