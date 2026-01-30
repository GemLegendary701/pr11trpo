using System.IO;
using System.Text.Json;
using System.Collections.ObjectModel;

namespace pr7trpo
{
    public static class Json
    {
        public static void SaveDoctor(Doctor doctor, string doctorId)
        {
            string fileName = $"D_{doctorId}.json";
            string json = JsonSerializer.Serialize(doctor);
            File.WriteAllText(fileName, json);
        }

        public static Doctor LoadDoctor(string doctorId)
        {
            string fileName = $"D_{doctorId}.json";
            if (!File.Exists(fileName))
            {
                return null;
            }
            string json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<Doctor>(json);
        }

        public static void SavePatient(Patient patient, string patientId)
        {
            string fileName = $"P_{patientId}.json";
            string json = JsonSerializer.Serialize(patient);
            File.WriteAllText(fileName, json);
        }

        public static Patient LoadPatient(string patientId)
        {
            string fileName = $"P_{patientId}.json";
            if (!File.Exists(fileName))
            {
                return null;
            }
            string json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<Patient>(json);
        }

        public static ObservableCollection<PatientItem> LoadAllPatients()
        {
            var patients = new ObservableCollection<PatientItem>();
            string[] files = Directory.GetFiles(Directory.GetCurrentDirectory(), "P_*.json");

            foreach (string file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);
                    Patient patient = JsonSerializer.Deserialize<Patient>(json);
                    if (patient != null)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(file);
                        string id = fileName.Substring(2);
                        patients.Add(new PatientItem(patient, id));
                    }
                }
                catch { }
            }

            return patients;
        }
    }
}