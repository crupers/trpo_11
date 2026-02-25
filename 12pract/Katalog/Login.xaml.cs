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
    /// Логика взаимодействия для Login.xaml
    /// </summary>
    public partial class Login : Page
    {
        private string _loginId = "";
        public string LoginId
        {
            get => _loginId;
            set
            {
                _loginId = value;
            }
        }

        private string _loginPassword = "";
        public string LoginPassword
        {
            get => _loginPassword;
            set
            {
                _loginPassword = value;
            }
        }
        public Login()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += (s, e) => UpdateThemeButtonText();

        
        }
        private void UpdateThemeButtonText()
        {
            string themeName = ThemeHelper.IsDarkTheme ? "Темная" : "Светлая";
            ThemeToggleButton.Content = $"Тема: {themeName} ▼";
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            LoginPassword = ((PasswordBox)sender).Password;
        }

      

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginId) || string.IsNullOrEmpty(LoginPassword))
            {
                MessageBox.Show("Введите ID и пароль", "Ошибка");
                return;
            }

            var doctor = Doctor.LoadFromFile(LoginId);
            if (doctor == null)
            {
                MessageBox.Show("Доктор с таким ID не найден", "Ошибка");
                return;
            }

            if (doctor.Password != LoginPassword)
            {
                MessageBox.Show("Неверный пароль", "Ошибка");
                return;
            }

            NavigationService.Navigate(new DoctorMainPage(doctor));
        }

        private void ChangeThemeButton_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle();
        }

        private void ThemeButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.ContextMenu != null)
            {
                button.ContextMenu.PlacementTarget = button;
                button.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
                button.ContextMenu.IsOpen = true;
            }
        }
        private void LightTheme_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.sLightTheme();
        }
      
        private void DarkTheme_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.sDarkTheme();
        }
    }
}
