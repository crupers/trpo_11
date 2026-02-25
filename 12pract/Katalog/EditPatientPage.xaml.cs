using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public partial class EditPatientPage : Page
    {
        private Doctor _currentDoctor;
        private Pacient _currentPatient;
        private ObservableCollection<Pacient> _patientsList;
        private Pacient _editedPatient;

      
        public Pacient CurrentPatient
        {
            get => _currentPatient;
            set
            {
                if (_currentPatient != value)
                {
                    _currentPatient = value;
                    OnPropertyChanged();
                }
            }
        }

        public Pacient EditedPatient
        {
            get => _editedPatient;
            set
            {
                if (_editedPatient != value)
                {
                    _editedPatient = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime? _birthDate;
        public DateTime? BirthDate
        {
            get => _birthDate;
            set
            {
                if (_birthDate != value)
                {
                    _birthDate = value;
                    if (value.HasValue)
                    {
                        EditedPatient.Birthday = value.Value.ToString("dd.MM.yyyy");
                    }
                    OnPropertyChanged();
                }
            }
        }

        public EditPatientPage(Doctor doctor, Pacient patient, ObservableCollection<Pacient> patientsList)
        {
            InitializeComponent();
            _currentDoctor = doctor;
            _currentPatient = patient;
            _patientsList = patientsList;

            _editedPatient = new Pacient
            {
                Id = patient.Id,
                LastName = patient.LastName,
                Name = patient.Name,
                MiddleName = patient.MiddleName,
                Birthday = patient.Birthday,
                PhoneNumber = patient.PhoneNumber,
                AppointmentStories = patient.AppointmentStories
            };

            if (DateTime.TryParseExact(patient.Birthday, "dd.MM.yyyy",
                null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
            {
                BirthDate = parsedDate;
            }

            DataContext = this;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(EditedPatient.LastName) ||
                string.IsNullOrEmpty(EditedPatient.Name) ||
                string.IsNullOrEmpty(EditedPatient.MiddleName))
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка");
                return;
            }

            _currentPatient.LastName = EditedPatient.LastName;
            _currentPatient.Name = EditedPatient.Name;
            _currentPatient.MiddleName = EditedPatient.MiddleName;
            _currentPatient.Birthday = EditedPatient.Birthday;
            _currentPatient.PhoneNumber = EditedPatient.PhoneNumber;

            _currentPatient.SaveToFile();

            if (_patientsList != null)
            {
                int index = _patientsList.IndexOf(_currentPatient);
                if (index >= 0)
                {
                    _patientsList[index] = _currentPatient;
                }
            }

            MessageBox.Show("Изменения сохранены", "Успех");
            NavigationService.GoBack();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}