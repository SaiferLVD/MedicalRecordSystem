using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalRecordSystem.Data
{
    public class SafeDeleteService
    {
        private readonly MedicalDbContext _context;

        public SafeDeleteService(MedicalDbContext context)
        {
            _context = context;
        }

        public bool CanDeletePatient(int patientId, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Проверяем, есть ли связанные записи
            bool hasAppointments = _context.Appointments.Any(a => a.PatientId == patientId);
            bool hasDiagnoses = _context.Diagnoses.Any(d => d.PatientId == patientId);
            bool hasHistories = _context.MedicalHistories.Any(h => h.PatientId == patientId);

            if (hasAppointments || hasDiagnoses || hasHistories)
            {
                errorMessage = "Пациент имеет связанные записи. ";
                if (hasAppointments) errorMessage += "Есть приемы. ";
                if (hasDiagnoses) errorMessage += "Есть диагнозы. ";
                if (hasHistories) errorMessage += "Есть история болезни. ";
                errorMessage += "Сначала удалите связанные записи.";

                return false;
            }

            return true;
        }

        public bool CanDeleteDoctor(int doctorId, out string errorMessage)
        {
            errorMessage = string.Empty;

            bool hasAppointments = _context.Appointments.Any(a => a.DoctorId == doctorId);
            bool hasDiagnoses = _context.Diagnoses.Any(d => d.DoctorId == doctorId);
            bool hasHistories = _context.MedicalHistories.Any(h => h.DoctorId == doctorId);

            if (hasAppointments || hasDiagnoses || hasHistories)
            {
                errorMessage = "Врач имеет связанные записи. ";
                if (hasAppointments) errorMessage += "Есть приемы. ";
                if (hasDiagnoses) errorMessage += "Есть диагнозы. ";
                if (hasHistories) errorMessage += "Есть записи в истории. ";
                errorMessage += "Сначала удалите или переназначьте записи.";

                return false;
            }

            return true;
        }

        public void DeletePatientWithAllData(int patientId)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // Удаляем в правильном порядке (от зависимых к основным)

                // 1. Рецепты через диагнозы
                var diagnosisIds = _context.Diagnoses
                    .Where(d => d.PatientId == patientId)
                    .Select(d => d.Id)
                    .ToList();

                var prescriptions = _context.Prescriptions
                    .Where(p => diagnosisIds.Contains(p.DiagnosisId))
                    .ToList();

                _context.Prescriptions.RemoveRange(prescriptions);
                _context.SaveChanges();

                // 2. Диагнозы
                var diagnoses = _context.Diagnoses
                    .Where(d => d.PatientId == patientId)
                    .ToList();

                _context.Diagnoses.RemoveRange(diagnoses);
                _context.SaveChanges();

                // 3. История болезни
                var histories = _context.MedicalHistories
                    .Where(m => m.PatientId == patientId)
                    .ToList();

                _context.MedicalHistories.RemoveRange(histories);
                _context.SaveChanges();

                // 4. Приемы
                var appointments = _context.Appointments
                    .Where(a => a.PatientId == patientId)
                    .ToList();

                _context.Appointments.RemoveRange(appointments);
                _context.SaveChanges();

                // 5. Пациент
                var patient = _context.Patients.Find(patientId);
                if (patient != null)
                {
                    _context.Patients.Remove(patient);
                    _context.SaveChanges();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void ReassignPatientRecords(int oldPatientId, int newPatientId)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // Переназначаем приемы
                var appointments = _context.Appointments
                    .Where(a => a.PatientId == oldPatientId)
                    .ToList();

                foreach (var appointment in appointments)
                {
                    appointment.PatientId = newPatientId;
                }

                // Переназначаем диагнозы
                var diagnoses = _context.Diagnoses
                    .Where(d => d.PatientId == oldPatientId)
                    .ToList();

                foreach (var diagnosis in diagnoses)
                {
                    diagnosis.PatientId = newPatientId;
                }

                // Переназначаем историю
                var histories = _context.MedicalHistories
                    .Where(h => h.PatientId == oldPatientId)
                    .ToList();

                foreach (var history in histories)
                {
                    history.PatientId = newPatientId;
                }

                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
