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

namespace _12pract.Katalog
{
    /// <summary>
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private Doctor _newDoctor = new Doctor();
        public Doctor NewDoctor
        {
            get => _newDoctor;
            set
            {
                _newDoctor = value;
            }
        }

        private string _password = "";
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
            }
        }

        private string _confirmPassword = "";
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
            }
        }

        private Random _rnd = new Random();
        public RegisterPage()
        {
            InitializeComponent();
            DataContext = this;
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            Password = ((PasswordBox)sender).Password;
            NewDoctor.Password = Password;
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ConfirmPassword = ((PasswordBox)sender).Password;
        }

        private string GenerateDoctorId()
        {
            string newId = "";
            bool idExists = true;
            int maxAttempts = 100;

            for (int i = 0; i < maxAttempts && idExists; i++)
            {
                newId = _rnd.Next(10000, 99999).ToString();
                idExists = Doctor.Exists(newId);
            }
            return newId;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NewDoctor.LastName) ||
                string.IsNullOrEmpty(NewDoctor.Name) ||
                string.IsNullOrEmpty(NewDoctor.MiddleName) ||
                string.IsNullOrEmpty(NewDoctor.Specialisation) ||
                string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка");
                return;
            }

            if (Password != ConfirmPassword)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка");
                return;
            }

            string newId = GenerateDoctorId();
            NewDoctor.Id = newId;
            NewDoctor.SaveToFile();

            GeneratedIdText.Text = $"Ваш ID: {newId}";
            MessageBox.Show($"Регистрация успешна!\nВаш ID: {newId}", "Успех");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
