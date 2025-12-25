using MedicalRecordSystem.Data;
using MedicalRecordSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MedicalRecordSystem.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly MedicalDbContext _context;

        private ObservableCollection<Patient> _patients;
        private ObservableCollection<Doctor> _doctors;
        private ObservableCollection<Appointment> _appointments;
        private ObservableCollection<Diagnosis> _diagnoses;
        private ObservableCollection<MedicalHistory> _medicalHistories;

        private Patient _selectedPatient;
        private Doctor _selectedDoctor;
        private Appointment _selectedAppointment;
        private Diagnosis _selectedDiagnosis;

        private string _searchText;

        public MainViewModel()
        {
            _context = new MedicalDbContext();
            LoadData();
        }

        public ObservableCollection<Patient> Patients
        {
            get => _patients;
            set
            {
                _patients = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Doctor> Doctors
        {
            get => _doctors;
            set
            {
                _doctors = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Appointment> Appointments
        {
            get => _appointments;
            set
            {
                _appointments = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Diagnosis> Diagnoses
        {
            get => _diagnoses;
            set
            {
                _diagnoses = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<MedicalHistory> MedicalHistories
        {
            get => _medicalHistories;
            set
            {
                _medicalHistories = value;
                OnPropertyChanged();
            }
        }

        public Patient SelectedPatient
        {
            get => _selectedPatient;
            set
            {
                _selectedPatient = value;
                OnPropertyChanged();
                if (value != null)
                {
                    LoadPatientData();
                }
            }
        }

        public Doctor SelectedDoctor
        {
            get => _selectedDoctor;
            set
            {
                _selectedDoctor = value;
                OnPropertyChanged();
            }
        }

        public Appointment SelectedAppointment
        {
            get => _selectedAppointment;
            set
            {
                _selectedAppointment = value;
                OnPropertyChanged();
            }
        }

        public Diagnosis SelectedDiagnosis
        {
            get => _selectedDiagnosis;
            set
            {
                _selectedDiagnosis = value;
                OnPropertyChanged();
                if (value != null)
                {
                    LoadDiagnosisPrescriptions();
                }
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                SearchPatients();
            }
        }

        private void LoadData()
        {
            try
            {
                Patients = new ObservableCollection<Patient>(_context.Patients.ToList());
                Doctors = new ObservableCollection<Doctor>(_context.Doctors.ToList());
                Appointments = new ObservableCollection<Appointment>(_context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .ToList());
                Diagnoses = new ObservableCollection<Diagnosis>(_context.Diagnoses
                    .Include(d => d.Patient)
                    .Include(d => d.Doctor)
                    .ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\n\n" +
                               "Проверьте:\n" +
                               "1. Запущен ли SQL Server Express\n" +
                               "2. Существует ли база данных MedicineBase\n" +
                               "3. Строку подключения в MedicalDbContext.cs",
                               "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPatientData()
        {
            if (SelectedPatient != null)
            {
                try
                {
                    // Загружаем приемы пациента
                    var appointments = _context.Appointments
                        .Include(a => a.Patient)
                        .Include(a => a.Doctor)
                        .Where(a => a.PatientId == SelectedPatient.Id)
                        .ToList();
                    Appointments = new ObservableCollection<Appointment>(appointments);

                    // Загружаем диагнозы пациента
                    var diagnoses = _context.Diagnoses
                        .Include(d => d.Patient)
                        .Include(d => d.Doctor)
                        .Where(d => d.PatientId == SelectedPatient.Id)
                        .ToList();
                    Diagnoses = new ObservableCollection<Diagnosis>(diagnoses);

                    // Загружаем историю болезни пациента
                    var medicalHistories = _context.MedicalHistories
                        .Include(m => m.Patient)
                        .Include(m => m.Doctor)
                        .Where(m => m.PatientId == SelectedPatient.Id)
                        .ToList();
                    MedicalHistories = new ObservableCollection<MedicalHistory>(medicalHistories);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных пациента: {ex.Message}");
                }
            }
        }

        private void LoadDiagnosisPrescriptions()
        {
            // Этот метод может быть реализован для загрузки рецептов по диагнозу
        }

        private void SearchPatients()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Patients = new ObservableCollection<Patient>(_context.Patients.ToList());
            }
            else
            {
                try
                {
                    var searchTerm = SearchText.ToLower();
                    var filtered = _context.Patients
                        .Where(p => p.LastName.ToLower().Contains(searchTerm) ||
                                   p.FirstName.ToLower().Contains(searchTerm) ||
                                   p.Phone.Contains(searchTerm) ||
                                   (p.Email != null && p.Email.ToLower().Contains(searchTerm)))
                        .ToList();
                    Patients = new ObservableCollection<Patient>(filtered);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка поиска: {ex.Message}");
                }
            }
        }

        // CRUD операции для Пациентов
        public void AddPatient()
        {
            try
            {
                var newPatient = new Patient
                {
                    FirstName = "Новый",
                    LastName = "Пациент",
                    BirthDate = DateTime.Now.AddYears(-30),
                    Phone = "+70000000000",
                    Email = "example@email.com"
                };

                _context.Patients.Add(newPatient);
                _context.SaveChanges();
                Patients.Add(newPatient);
                SelectedPatient = newPatient;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления пациента: {ex.Message}");
            }
        }

        public void UpdatePatient()
        {
            if (SelectedPatient != null)
            {
                try
                {
                    _context.SaveChanges();
                    MessageBox.Show("Данные пациента обновлены", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}");
                }
            }
        }

        public void DeletePatient()
        {
            if (SelectedPatient != null && MessageBox.Show(
                "Удалить пациента и все связанные записи?\n" +
                "Будут удалены все приемы, диагнозы и история болезни.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Patients.Remove(SelectedPatient);
                    _context.SaveChanges();
                    Patients.Remove(SelectedPatient);
                    SelectedPatient = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}\n" +
                                   "Возможно, есть связанные записи, которые нужно удалить отдельно.");
                }
            }
        }

        // CRUD операции для Врачей
        public void AddDoctor()
        {
            try
            {
                var newDoctor = new Doctor
                {
                    FirstName = "Новый",
                    LastName = "Врач",
                    Specialization = "Терапевт",
                    Phone = "+70000000000",
                    RoomNumber = "100"
                };

                _context.Doctors.Add(newDoctor);
                _context.SaveChanges();
                Doctors.Add(newDoctor);
                SelectedDoctor = newDoctor;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления врача: {ex.Message}");
            }
        }

        public void UpdateDoctor()
        {
            if (SelectedDoctor != null)
            {
                try
                {
                    _context.SaveChanges();
                    MessageBox.Show("Данные врача обновлены", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}");
                }
            }
        }

        public void DeleteDoctor()
        {
            if (SelectedDoctor != null && MessageBox.Show(
                "Удалить врача?\n" +
                "Убедитесь, что у врача нет активных назначений.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Doctors.Remove(SelectedDoctor);
                    _context.SaveChanges();
                    Doctors.Remove(SelectedDoctor);
                    SelectedDoctor = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}\n" +
                                   "Врач может иметь связанные записи.");
                }
            }
        }

        // CRUD операции для Приемов
        public void AddAppointment()
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Doctors.Count == 0)
            {
                MessageBox.Show("Нет врачей в базе", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newAppointment = new Appointment
                {
                    PatientId = SelectedPatient.Id,
                    DoctorId = Doctors.First().Id,
                    AppointmentDate = DateTime.Now,
                    Status = "Запланирован",
                    Notes = "Новый прием"
                };

                _context.Appointments.Add(newAppointment);
                _context.SaveChanges();

                var appointmentWithDetails = _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .FirstOrDefault(a => a.Id == newAppointment.Id);

                if (appointmentWithDetails != null)
                {
                    Appointments.Add(appointmentWithDetails);
                    SelectedAppointment = appointmentWithDetails;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления приема: {ex.Message}");
            }
        }

        public void UpdateAppointment()
        {
            if (SelectedAppointment != null)
            {
                try
                {
                    _context.SaveChanges();
                    MessageBox.Show("Данные приема обновлены", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}");
                }
            }
        }

        public void DeleteAppointment()
        {
            if (SelectedAppointment != null && MessageBox.Show(
                "Удалить запись о приеме?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Appointments.Remove(SelectedAppointment);
                    _context.SaveChanges();
                    Appointments.Remove(SelectedAppointment);
                    SelectedAppointment = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        // Статистика
        public void ShowStatistics()
        {
            try
            {
                var totalPatients = _context.Patients.Count();
                var totalDoctors = _context.Doctors.Count();
                var totalAppointments = _context.Appointments.Count();
                var totalDiagnoses = _context.Diagnoses.Count();

                var message = $"Статистика клиники:\n\n" +
                             $"Всего пациентов: {totalPatients}\n" +
                             $"Всего врачей: {totalDoctors}\n" +
                             $"Всего приемов: {totalAppointments}\n" +
                             $"Всего диагнозов: {totalDiagnoses}";

                MessageBox.Show(message, "Статистика",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения статистики: {ex.Message}");
            }
        }

        // Поиск ближайших приемов (напоминания)
        public void ShowUpcomingAppointments()
        {
            try
            {
                var upcoming = _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .Where(a => a.AppointmentDate >= DateTime.Now &&
                               a.AppointmentDate <= DateTime.Now.AddDays(7))
                    .OrderBy(a => a.AppointmentDate)
                    .ToList();

                if (upcoming.Any())
                {
                    var message = "Ближайшие приемы (7 дней):\n\n";
                    foreach (var app in upcoming)
                    {
                        message += $"{app.AppointmentDate:dd.MM.yyyy HH:mm} - " +
                                  $"{app.Patient.LastName} {app.Patient.FirstName} -> " +
                                  $"{app.Doctor.LastName} ({app.Doctor.Specialization})\n";
                    }

                    MessageBox.Show(message, "Напоминания",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Нет запланированных приемов на ближайшие 7 дней",
                        "Напоминания", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения приемов: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
