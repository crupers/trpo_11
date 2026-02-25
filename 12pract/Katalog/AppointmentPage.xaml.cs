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
    /// Логика взаимодействия для AppointmentPage.xaml
    /// </summary>
    public partial class AppointmentPage : Page
    {
        private Doctor _currentDoctor;
        private Pacient _currentPatient;
        public Pacient CurrentPatient
        {
            get => _currentPatient;
            set => _currentPatient = value;
        }
        private Appoint _newAppointment = new Appoint();

        public Appoint NewAppointment
        {
            get => _newAppointment;
            set
            {
                _newAppointment = value;
            }
        }

        private DateTime? _appointmentDate;
        public DateTime? AppointmentDate
        {
            get => _appointmentDate;
            set
            {
                _appointmentDate = value;
                if (value.HasValue)
                {
                    NewAppointment.Date = value.Value.ToString("dd.MM.yyyy");
                }
            }
        }

        public string DaysSinceLastAppointment
        {
            get
            {
                if (_currentPatient == null || _currentPatient.AppointmentStories == null)
                    return "Первый прием в клинике";

                return DateHelper.GetDaysSinceLastAppointment(_currentPatient.AppointmentStories.ToList());
            }
        }

   
        public bool HasPreviousAppointments
        {
            get
            {
                return _currentPatient != null &&
                       _currentPatient.AppointmentStories != null &&
                       _currentPatient.AppointmentStories.Count > 0;
            }
        }

        public Appoint LastAppointment => _currentPatient?.GetLastAppointment();

        public AppointmentPage(Doctor doctor, Pacient patient)
        {
            InitializeComponent();
            _currentDoctor = doctor;
            _currentPatient = patient;
            AppointmentDate = DateTime.Now;
            NewAppointment.DoctorId = doctor.Id;
            LoadAppointmentHistory();
            DataContext = this;
        }

        private void LoadAppointmentHistory()
        {
            var updatedPatient = Pacient.LoadFromFile(_currentPatient.Id);
            if (updatedPatient != null)
            {
                _currentPatient.AppointmentStories = updatedPatient.AppointmentStories;
                System.Diagnostics.Debug.WriteLine($"Загружено записей в историю: {_currentPatient.AppointmentStories?.Count ?? 0}");

               
                OnPropertyChanged(nameof(DaysSinceLastAppointment));
                OnPropertyChanged(nameof(HasPreviousAppointments));
            }
        }

        private void SaveAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NewAppointment.Diagnosis))
            {
                MessageBox.Show("Введите диагноз", "Ошибка");
                return;
            }

            if (string.IsNullOrEmpty(NewAppointment.Date))
            {
                NewAppointment.Date = DateTime.Now.ToString("dd.MM.yyyy");
            }

            var appointment = new Appoint
            {
                Date = NewAppointment.Date,
                DoctorId = _currentDoctor.Id,
                Diagnosis = NewAppointment.Diagnosis,
                Recommendations = NewAppointment.Recommendations
            };

           
            _currentPatient.AppointmentStories.Add(appointment);

          
            _currentPatient.SaveToFile();

            MessageBox.Show($"Прием сохранен\nДата: {appointment.Date}\nДиагноз: {appointment.Diagnosis}", "Успех");

           
            LoadAppointmentHistory();

            NewAppointment = new Appoint
            {
                Date = DateTime.Now.ToString("dd.MM.yyyy"),
                DoctorId = _currentDoctor.Id
            };
            AppointmentDate = DateTime.Now;

        
            OnPropertyChanged(nameof(NewAppointment));
            OnPropertyChanged(nameof(AppointmentDate));
            OnPropertyChanged(nameof(DaysSinceLastAppointment));
            OnPropertyChanged(nameof(HasPreviousAppointments));
        }
        
        private void EditPatientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPatientPage(_currentDoctor, _currentPatient, null));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        // Добавляем INotifyPropertyChanged для обновления привязок
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}