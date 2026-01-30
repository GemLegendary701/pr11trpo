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
    public partial class AppointmentPage : Page
    {
        private Patient _patient;
        private string _patientId;
        private string _doctorId;

        public AppointmentPage(Patient patient, string patientId, string doctorId)
        {
            InitializeComponent();

            _patient = patient;
            _patientId = patientId;
            _doctorId = doctorId;

            Appointment newAppointment = new Appointment
            {
                Date = DateTime.Now,
                DoctorId = _doctorId,
                Diagnosis = "",
                Recommendations = ""
            };
            DataContext = newAppointment;
            PatientInfoTextBox.Text = $"{patient.LastName} {patient.Name} {patient.MiddleName}";
            PatientIdTextBlock.Text = $"ID пациента: {patientId}";
            AgeTextBlock.Text = $"{patient.Age} лет";
            StatusTextBlock.Text = patient.IsAdult ? "Совершеннолетний" : "Несовершеннолетний";
            DaysSinceLastAppointmentTextBlock.Text = patient.DaysSinceLastAppointment;

            AppointmentsListView.ItemsSource = _patient.Appointment;
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Appointment currentAppointment = DataContext as Appointment;

            if (currentAppointment == null || string.IsNullOrWhiteSpace(currentAppointment.Diagnosis))
            {
                MessageBox.Show("Введите диагноз");
                return;
            }
            _patient.Appointment.Add(currentAppointment);
            Json.SavePatient(_patient, _patientId);
            Appointment nextAppointment = new Appointment
            {
                Date = DateTime.Now,
                DoctorId = _doctorId,
                Diagnosis = "",
                Recommendations = ""
            };

            DataContext = nextAppointment;
            _patient.NotifyAppointmentAdded();
            DaysSinceLastAppointmentTextBlock.Text = _patient.DaysSinceLastAppointment;

            MessageBox.Show("Прием сохранен");
            AppointmentsListView.ItemsSource = null;
            AppointmentsListView.ItemsSource = _patient.Appointment;
        }
        private void EditPatientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPatientPage(_patient, _patientId));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}