using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для DoctorMainPage.xaml
    /// </summary>
    public partial class DoctorMainPage : Page
    {
        private Doctor _currentDoctor;
        public Doctor CurrentDoctor
        {
            get => _currentDoctor;
            set
            {
                _currentDoctor = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Pacient> _patients;
        public ObservableCollection<Pacient> Patients
        {
            get => _patients;
            set
            {
                _patients = value;
                OnPropertyChanged();
            }
        }

        private Pacient _selectedPatient;
        public Pacient SelectedPatient
        {
            get => _selectedPatient;
            set
            {
                _selectedPatient = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPatientSelected));
            }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public bool IsPatientSelected => SelectedPatient != null;
        public DoctorMainPage(Doctor doctor)
        {
            InitializeComponent();
            CurrentDoctor = doctor;
            Patients = new ObservableCollection<Pacient>();
            LoadPatients();
            DataContext = this;
        }
        private void LoadPatients()
        {
            Patients.Clear();

            Debug.WriteLine("Начинаем загрузку пациентов...");

            if (!Directory.Exists("Pacients"))
            {
                Debug.WriteLine("Папка 'Pacients' не существует");
                return;
            }

            var files = System.IO.Directory.GetFiles("Pacients", "P_*.json");
            Debug.WriteLine($"Найдено файлов: {files.Length}");

            foreach (var file in files)
            {
                try
                {
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(file);
                    string id = fileName.Replace("P_", "");

                    Debug.WriteLine($"Загружаем пациента ID: {id}");

                    var patient = Pacient.LoadFromFile(id);
                    if (patient != null)
                    {
                        Patients.Add(patient);
                        Debug.WriteLine($"Добавлен пациент: {patient.LastName} {patient.Name}");
                    }
                    else
                    {
                        Debug.WriteLine($"Не удалось загрузить пациента ID: {id}");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Ошибка загрузки пациента: {ex.Message}");
                    MessageBox.Show($"Ошибка загрузки пациента: {ex.Message}");
                }
            }

            Debug.WriteLine($"Итого загружено пациентов: {Patients.Count}");
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(SearchText))
                {
                    MessageBox.Show("Введите текст для поиска", "Ошибка");
                    return;
                }


                if (Patients.Count == 0)
                {
                    MessageBox.Show("Нет пациентов для поиска", "Информация");
                    return;
                }
                var found = Patients.FirstOrDefault(p =>
                    (p.Id != null && p.Id.Contains(SearchText)) ||
                    (p.LastName != null && p.LastName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                    (p.Name != null && p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));

                if (found != null)
                {
                    SelectedPatient = found;
                    MessageBox.Show($"Найден пациент: {found.LastName} {found.Name}", "Результат поиска");
                }
                else
                {
                    MessageBox.Show($"Пациент '{SearchText}' не найден", "Результат поиска");
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void CreatePatientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatientPage(CurrentDoctor));
        }

        private void StarttButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new AppointmentPage(CurrentDoctor, SelectedPatient));
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new EditPatientPage(CurrentDoctor, SelectedPatient, Patients));
            }
        }

        private void PatientList_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new AppointmentPage(CurrentDoctor, SelectedPatient));
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Login());
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
         
        }
    }
}
