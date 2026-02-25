using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
   
    public partial class CreatePatientPage : Page
    {
        private Doctor _currentDoctor;
        private Pacient _newPatient = new Pacient();
        public Pacient NewPatient
        {
            get => _newPatient;
            set
            {
                _newPatient = value;
            }
        }

        private DateTime? _birthDate;
        public DateTime? BirthDate
        {
            get => _birthDate;
            set
            {
                _birthDate = value;
                if (value.HasValue)
                {
                    NewPatient.Birthday = value.Value.ToString("dd.MM.yyyy");
                }
            }
        }

        private Random _rnd = new Random();
        public CreatePatientPage(Doctor doctor)
        {
            InitializeComponent();
            _currentDoctor = doctor;
            DataContext = this;
        }
        private string GeneratePatientId()
        {
            // Создаем папку если не существует
            Directory.CreateDirectory("Pacients");

            string newId = "";
            bool idExists = true;
            int maxAttempts = 100;
            int attempt = 0;

            // Генерируем 8-значные ID (от 10000000 до 99999999)
            while (idExists && attempt < maxAttempts)
            {
                // Включаем верхнюю границу (8 знаков)
                newId = _rnd.Next(10000000, 100000000).ToString(); // От 10000000 до 99999999
                idExists = Pacient.Exists(newId);

                // Отладочная информация
                Debug.WriteLine($"Попытка {attempt + 1}: ID={newId}, exists={idExists}");

                attempt++;
            }

            // Если после всех попыток не нашли свободный ID
            if (idExists)
            {
                // Альтернативный подход - использовать Guid или timestamp
                newId = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                Debug.WriteLine($"Используем timestamp ID: {newId}");
            }

            return newId;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем обязательные поля
            if (string.IsNullOrWhiteSpace(NewPatient.LastName))
            {
                MessageBox.Show("Фамилия обязательна для заполнения", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPatient.Name))
            {
                MessageBox.Show("Имя обязательно для заполнения", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPatient.MiddleName))
            {
                MessageBox.Show("Отчество обязательно для заполнения", "Ошибка");
                return;
            }

            if (BirthDate == null)
            {
                MessageBox.Show("Дата рождения обязательна для заполнения", "Ошибка");
                return;
            }

            // Проверяем телефон
            if (string.IsNullOrWhiteSpace(NewPatient.PhoneNumber))
            {
                MessageBox.Show("Телефон обязателен для заполнения", "Ошибка");
                return;
            }

            // Убираем все нецифры из телефона
            var digits = new string(NewPatient.PhoneNumber.Where(char.IsDigit).ToArray());

            // Берем последние 10 цифр (отбрасываем код страны если он есть)
            if (digits.Length >= 10)
            {
                NewPatient.PhoneNumber = digits.Substring(digits.Length - 10, 10);
            }
            string newId = GeneratePatientId();
            NewPatient.Id = newId;

            // Форматируем телефон для хранения (сохраняем только цифры)
            NewPatient.PhoneNumber = digits;

            NewPatient.SaveToFile();

            GeneratedIdText.Text = $"ID пациента: {newId}";
            MessageBox.Show($"Пациент успешно создан!\nID: {newId}", "Успех");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
       
    }
}
