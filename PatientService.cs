using LabManagement.Patient.Repo;
using System;
using System.Collections.Generic;

namespace LabManagement.Patient.Services
{
    public class PatientService
    {
        private PatientRepo repo;

        public PatientService()
        {
            repo = new PatientRepo();
        }

        // Add Patient
        public bool AddPatient(PatientModel patient)
        {
            if (GetPatientById(patient.GetPatient_ID()) != null)
            {
                return false;
            }

            repo.AddPatient(patient);
            return true;
        }

        // Search Patient By ID
        public PatientModel GetPatientById(int patient_id)
        {
            List<PatientModel> patients = repo.GetAllPatients();

            foreach (PatientModel patient in patients)
            {
                if (patient.GetPatient_ID() == patient_id)
                {
                    return patient;
                }
            }

            return null;
        }

        // Get All Patients
        public List<PatientModel> GetAllPatients()
        {
            return repo.GetPatientsFromFile();
        }

        // Update Patient
        public bool UpdatePatient(int patient_id, PatientModel updatedPatient)
        {
            List<PatientModel> patients = repo.GetPatientsFromFile();

            foreach (PatientModel patient in patients)
            {
                if (patient.GetPatient_ID() == patient_id)
                {
                    patient.SetName(updatedPatient.GetName());
                    patient.SetAge(updatedPatient.GetAge());
                    patient.SetGender(updatedPatient.GetGender());
                    patient.SetPhone(updatedPatient.GetPhone());
                    patient.SetEmail(updatedPatient.GetEmail());
                    patient.SetReferredDoctor(updatedPatient.GetReferredDoctor());
                    patient.SetMedicalHistory(updatedPatient.GetMedicalHistory());
                    patient.SetComments(updatedPatient.GetComments());

                    repo.SaveAllDataIntoFile(patients);

                    return true;
                }
            }

            return false;
        }

        // Delete Patient
        public bool DeletePatient(int patient_id)
        {
            List<PatientModel> patients = repo.GetPatientsFromFile();

            for (int i = 0; i < patients.Count; i++)
            {
                if (patients[i].GetPatient_ID() == patient_id)
                {
                    patients.RemoveAt(i);
                    repo.SaveAllDataIntoFile(patients);
                    return true;
                }
            }

            return false;
        }

        // Partial Search By Name
        public List<PatientModel> GetPatientByName(string name)
        {
            List<PatientModel> patients = repo.GetPatientsFromFile();
            List<PatientModel> result = new List<PatientModel>();

            foreach (PatientModel patient in patients)
            {
                string patientName = patient.GetName();

                if (name.Length <= patientName.Length)
                {
                    for (int i = 0; i <= patientName.Length - name.Length; i++)
                    {
                        int j;

                        for (j = 0; j < name.Length; j++)
                        {
                            if (patientName[i + j] != name[j])
                            {
                                break;
                            }
                        }

                        if (j == name.Length)
                        {
                            result.Add(patient);
                            break;
                        }
                    }
                }
            }

            return result;
        }

        // Search Patient By Category
        public List<PatientModel> Searchbycategory(string medicalhistory)
        {
            List<PatientModel> patients = repo.GetPatientsFromFile();
            List<PatientModel> result = new List<PatientModel>();

            foreach (PatientModel patient in patients)
            {
                if (patient.GetMedicalHistory() == medicalhistory)
                {
                    result.Add(patient);
                }
            }

            return result;
        }

        // Sort Patients By Age (Ascending)
        public List<PatientModel> SortAllPatients()
        {
            List<PatientModel> patients = repo.GetPatientsFromFile();

            for (int i = 0; i < patients.Count - 1; i++)
            {
                for (int j = 0; j < patients.Count - i - 1; j++)
                {
                    if (patients[j].GetAge() > patients[j + 1].GetAge())
                    {
                        PatientModel temp = patients[j];
                        patients[j] = patients[j + 1];
                        patients[j + 1] = temp;
                    }
                }
            }

            return patients;
        }
    }
}