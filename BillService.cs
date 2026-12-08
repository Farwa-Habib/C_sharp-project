using LabManagement.Bill.Repo;
using LabManagement.Patient;
using LabManagement.Patient.Services;
using LabManagement.Test;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

       
namespace LabManagement.Bill.Services
    {
        public class BillService
        {
            private BillRepo repo;
            private PatientService patientService;
            private TestService testService;

            public BillService()
            {
                repo = new BillRepo();
                patientService = new PatientService();
                testService = new TestService();
            }

        public BillModel GenerateBill(int patient_id)
        {
            PatientModel patient = patientService.GetPatientById(patient_id);

            if (patient == null)
            {
                return null;
            }

            List<TestModel> tests =
                testService.GetTestsByPatientId(patient_id);

            if (tests.Count == 0)
            {
                return null;
            }

            decimal total = 0;

            foreach (TestModel test in tests)
            {
                total += test.GetPrice();
            }

            int billID = repo.GetNextBillID();

            BillModel bill = new BillModel(
                billID,
                patient_id,
                patient.GetName(),
                tests,
                total
            );

            bill.SetBill_ID(repo.SaveInFile(bill));

            return bill;
        }

        public List<string> GetAllBills()
        {
            return repo.GetAllBillsFromFile();
        }
        public void DeleteBill(int billID)
        {
            repo.DeleteBill(billID);
        }
       

    }
    }
