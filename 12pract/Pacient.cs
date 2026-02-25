using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;

namespace _12pract
{
    public class Pacient : INotifyPropertyChanged
    {
        private string _id;
        public string Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _middleName;
        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _birthday;
        public string Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (_phoneNumber != value)
                {
                    _phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        private ObservableCollection<Appoint> _appointmentStories;

        public ObservableCollection<Appoint> AppointmentStories
        {
            get => _appointmentStories ??= new ObservableCollection<Appoint>();
            set
            {
                if (_appointmentStories != value)
                {
                    _appointmentStories = value ?? new ObservableCollection<Appoint>();
                    OnPropertyChanged(nameof(AppointmentStories)); // Убедитесь, что это есть
                }
            }
        }


        private string _lastAppointment;
        public string LastAppointment
        {
            get => _lastAppointment;
            set
            {
                if (_lastAppointment != value)
                {
                    _lastAppointment = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastDoctorId;
        public string LastDoctorId
        {
            get => _lastDoctorId;
            set
            {
                if (_lastDoctorId != value)
                {
                    _lastDoctorId = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _diagnosis;
        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                if (_diagnosis != value)
                {
                    _diagnosis = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _recomendations;
        public string Recomendations
        {
            get => _recomendations;
            set
            {
                if (_recomendations != value)
                {
                    _recomendations = value;
                    OnPropertyChanged();
                }
            }
        }

        public Pacient()
        {
            AppointmentStories = new ObservableCollection<Appoint>();
        }

        public void SaveToFile()
        {
            if (string.IsNullOrEmpty(Id)) return;

            Directory.CreateDirectory("Pacients");
            string fileName = $"P_{Id}.json";
            string filePath = Path.Combine("Pacients", fileName);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(filePath, json);
        }

        public static Pacient LoadFromFile(string id)
        {
            string fileName = $"P_{id}.json";
            string filePath = Path.Combine("Pacients", fileName);

            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);

                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        Converters = { new ObservableCollectionConverter<Appoint>() }
                    };

                    var pacient = JsonSerializer.Deserialize<Pacient>(json, options);

                    if (pacient != null && !string.IsNullOrEmpty(pacient.LastAppointment))
                    {
                       
                        if (pacient.AppointmentStories.Count == 0 &&
                            !string.IsNullOrEmpty(pacient.Diagnosis))
                        {
                            pacient.AppointmentStories.Add(new Appoint
                            {
                                Date = pacient.LastAppointment,
                                DoctorId = pacient.LastDoctorId,
                                Diagnosis = pacient.Diagnosis,
                                Recommendations = pacient.Recomendations
                            });
                        }
                    }

                    return pacient;
                }
                catch (Exception ex)
                {
                   
                    return null;
                }
            }
            return null;
        }

        public void ResetFromFile(bool keepAppointmentInfo = true)
        {
            if (string.IsNullOrEmpty(Id)) return;

            var original = LoadFromFile(Id);
            if (original != null)
            {
                string currentLastAppointment = this.LastAppointment;
                string currentLastDoctorId = this.LastDoctorId;

                this.LastName = original.LastName;
                this.Name = original.Name;
                this.MiddleName = original.MiddleName;
                this.Birthday = original.Birthday;
                this.PhoneNumber = original.PhoneNumber;
                this.Diagnosis = original.Diagnosis;
                this.Recomendations = original.Recomendations;
                this.AppointmentStories = original.AppointmentStories;

                if (keepAppointmentInfo)
                {
                    this.LastAppointment = currentLastAppointment;
                    this.LastDoctorId = currentLastDoctorId;
                }
                else
                {
                    this.LastAppointment = original.LastAppointment;
                    this.LastDoctorId = original.LastDoctorId;
                }
            }
        }

        public static bool Exists(string id)
        {
            string fileName = $"P_{id}.json";
            string filePath = Path.Combine("Pacients", fileName);
            return File.Exists(filePath);
        }

        public static int GetCount()
        {
            if (!Directory.Exists("Pacients")) return 0;
            var files = Directory.GetFiles("Pacients", "P_*.json");
            return files.Length;
        }

      
        public void AddAppointment(string date, string doctorId, string diagnosis, string recommendations)
        {
            var appointment = new Appoint
            {
                Date = date,
                DoctorId = doctorId,
                Diagnosis = diagnosis,
                Recommendations = recommendations
            };

            AppointmentStories.Add(appointment);

         
            LastAppointment = date;
            LastDoctorId = doctorId;
            Diagnosis = diagnosis;
            Recomendations = recommendations;

            SaveToFile();
        }

       
        public Appoint GetLastAppointment()
        {
            if (AppointmentStories.Count > 0)
            {
                return AppointmentStories.Last();
            }
            return new Appoint
            {
                Date = LastAppointment,
                DoctorId = LastDoctorId,
                Diagnosis = Diagnosis,
                Recommendations = Recomendations
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private class ObservableCollectionConverter<T> : JsonConverter<ObservableCollection<T>>
        {
            public override ObservableCollection<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.Null)
                    return new ObservableCollection<T>();

                var list = JsonSerializer.Deserialize<List<T>>(ref reader, options);
                return new ObservableCollection<T>(list);
            }

            public override void Write(Utf8JsonWriter writer, ObservableCollection<T> value, JsonSerializerOptions options)
            {
                JsonSerializer.Serialize(writer, value?.ToList() ?? new List<T>(), options);
            }
        }
    }
}