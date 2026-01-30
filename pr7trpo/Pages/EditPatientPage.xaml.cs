using System;
using System.Collections.Generic;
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

namespace pr7trpo.Pages
{
    public partial class EditPatientPage : Page
    {
        private Patient _originalPatient;
        private Patient _editablePatient;
        private string _patientId;
        public EditPatientPage(Patient patient, string patientId)
        {
            InitializeComponent();
            _originalPatient = patient;
            _patientId = patientId;
            _editablePatient = new Patient
            {
                LastName = patient.LastName,
                Name = patient.Name,
                MiddleName = patient.MiddleName,
                Birthday = patient.Birthday,
                PhoneNumber = patient.PhoneNumber,
                Appointment = patient.Appointment
            };

            DataContext = _editablePatient;
            PatientIdTextBox.Text = patientId;
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _originalPatient.LastName = _editablePatient.LastName;
            _originalPatient.Name = _editablePatient.Name;
            _originalPatient.MiddleName = _editablePatient.MiddleName;
            _originalPatient.Birthday = _editablePatient.Birthday;
            _originalPatient.PhoneNumber = _editablePatient.PhoneNumber;

            Json.SavePatient(_originalPatient, _patientId);
            MessageBox.Show("Изменения сохранены");
            NavigationService.GoBack();
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _editablePatient.LastName = _originalPatient.LastName;
            _editablePatient.Name = _originalPatient.Name;
            _editablePatient.MiddleName = _originalPatient.MiddleName;
            _editablePatient.Birthday = _originalPatient.Birthday;
            _editablePatient.PhoneNumber = _originalPatient.PhoneNumber;
            DataContext = null;
            DataContext = _editablePatient;

            MessageBox.Show("Данные сброшены");
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}