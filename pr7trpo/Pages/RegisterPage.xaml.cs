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
using System.IO;
namespace pr7trpo.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string lastName = LastNameTextBox.Text.Trim();
            string firstName = FirstNameTextBox.Text.Trim();
            string middleName = MiddleNameTextBox.Text.Trim();
            string specialization = SpecializationTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;
            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(specialization) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }
            string newId;
            Random rnd = new Random();
            do
            {
                newId = rnd.Next(10000, 99999).ToString();
            }
            while (File.Exists($"D_{newId}.json"));
            Doctor newDoctor = new Doctor
            {
                LastName = lastName,
                Name = firstName,
                MiddleName = middleName,
                Specialization = specialization,
                Password = password
            };
            Json.SaveDoctor(newDoctor, newId);
            LastNameTextBox.Clear();
            FirstNameTextBox.Clear();
            MiddleNameTextBox.Clear();
            SpecializationTextBox.Clear();
            PasswordBox.Clear();
            ConfirmPasswordBox.Clear();
            MessageBox.Show($"Врач зарегистрирован. ID: {newId}");
            NavigationService.GoBack();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
