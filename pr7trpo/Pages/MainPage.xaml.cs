using pr7trpo;
using pr7trpo.Pages;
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

namespace pr7trpo.Pages
{
    public partial class MainPage : Page
    {
        public Doctor CurrentDoctor { get; set; }
        public string CurrentDoctorId { get; set; }
        public ObservableCollection<PatientItem> Patients { get; set; }
        public PatientItem SelectedPatientItem { get; set; }

        public MainPage(Doctor doctor, string doctorId)
        {
            InitializeComponent();

            CurrentDoctor = doctor;
            CurrentDoctorId = doctorId;
            Patients = Json.LoadAllPatients();
            SelectedPatientItem = null;
            DataContext = this;
        }

        private void CreatePatientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatientPage(Patients));
        }

        private void StartAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatientItem == null)
            {
                MessageBox.Show("Выберите пациента из списка");
                return;
            }

            NavigationService.Navigate(new AppointmentPage(
                SelectedPatientItem.Patient,
                SelectedPatientItem.Id,
                CurrentDoctorId));
        }

        private void EditPatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatientItem == null)
            {
                MessageBox.Show("Выберите пациента из списка");
                return;
            }

            NavigationService.Navigate(new EditPatientPage(
                SelectedPatientItem.Patient,
                SelectedPatientItem.Id));
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}