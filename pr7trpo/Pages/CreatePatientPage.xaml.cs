using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace pr7trpo.Pages
{
    public partial class CreatePatientPage : Page
    {
        private ObservableCollection<PatientItem> _patients;
        private Patient _newPatient;
        public CreatePatientPage(ObservableCollection<PatientItem> patients)
        {
            InitializeComponent();
            _patients = patients;
            _newPatient = new Patient
            {
                LastName = "",
                Name = "",
                MiddleName = "",
                Birthday = DateTime.Now,
                PhoneNumber = 0
            };

            DataContext = _newPatient;
            GeneratePatientId();
        }

        private void GeneratePatientId()
        {
            Random rnd = new Random();
            string newId;

            do
            {
                newId = rnd.Next(1000000, 9999999).ToString();
            }
            while (File.Exists($"P_{newId}.json"));
            PatientIdTextBox.Text = newId;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_newPatient.LastName) ||string.IsNullOrWhiteSpace(_newPatient.Name) ||!_newPatient.Birthday.HasValue)
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }
            Patient patientToSave = new Patient
            {
                LastName = _newPatient.LastName,
                Name = _newPatient.Name,
                MiddleName = _newPatient.MiddleName,
                Birthday = _newPatient.Birthday,
                PhoneNumber = _newPatient.PhoneNumber,
                Appointment = new ObservableCollection<Appointment>()
            };

            string patientId = PatientIdTextBox.Text;

            Json.SavePatient(patientToSave, patientId);
            _patients.Add(new PatientItem(patientToSave, patientId));

            MessageBox.Show($"Пациент создан. ID: {patientId}");
            NavigationService.GoBack();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}