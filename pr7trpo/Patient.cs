using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace pr7trpo
{
    public class Patient : INotifyPropertyChanged
    {
        private string _lastName;
        private string _name;
        private string _middleName;
        private DateTime? _birthday;
        private long _phoneNumber;
        private ObservableCollection<Appointment> _appointment;
        public Patient()
        {
            LastName = "Иванов";
            Name = "Иван";
            MiddleName = "Иванович";
            Birthday = new DateTime(1990, 1, 1);
            PhoneNumber = 79001234567L;
            Appointment = new ObservableCollection<Appointment>
            {
                new Appointment
                {
                    Date = new DateTime(2025, 10, 2),
                    DoctorId = "12345",
                    Diagnosis = "ОРВИ",
                    Recommendations = "Обильное питье, постельный режим"
                },
                new Appointment
                {
                    Date = new DateTime(2025, 10, 9),
                    DoctorId = "12345",
                    Diagnosis = "ОРВИ",
                    Recommendations = "Продолжать лечение"
                }
            };
        }
        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }
        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }
        public DateTime? Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Age));
                    OnPropertyChanged(nameof(IsAdult));
                }
            }
        }
        public long PhoneNumber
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
        public ObservableCollection<Appointment> Appointment
        {
            get => _appointment;
            set
            {
                if (_appointment != value)
                {
                    _appointment = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DaysSinceLastAppointment));
                }
            }
        }
        public string FullName => $"{LastName} {Name} {MiddleName}";
        public int Age
        {
            get
            {
                if (Birthday == null) return 0;

                DateTime birthDate = Birthday.Value;
                DateTime today = DateTime.Today;

                int age = today.Year - birthDate.Year;

                if (today.Month < birthDate.Month)
                {
                    age--;
                }
                else if (today.Month == birthDate.Month && today.Day < birthDate.Day)
                {
                    age--;
                }

                return age;
            }
        }

        public bool IsAdult => Age >= 18;

        public string DaysSinceLastAppointment
        {
            get
            {
                if (Appointment == null || Appointment.Count == 0)
                {
                    return "Первый прием в клинике";
                }

                var lastAppointment = Appointment
                    .OrderByDescending(a => a.Date)
                    .FirstOrDefault();

                if (lastAppointment == null)
                {
                    return "Первый прием в клинике";
                }

                DateTime lastDate = lastAppointment.Date;
                DateTime today = DateTime.Today;
                int days = (today - lastDate).Days;

                if (days == 0)
                {
                    return "Последний прием был сегодня";
                }
                else if (days == 1)
                {
                    return "1 день с последнего приема";
                }
                else if (days >= 2 && days <= 4)
                {
                    return $"{days} дня с последнего приема";
                }
                else
                {
                    return $"{days} дней с последнего приема";
                }
            }
        }
        public void NotifyAppointmentAdded()
        {
            OnPropertyChanged(nameof(DaysSinceLastAppointment));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}