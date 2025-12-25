using MedicalRecordSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace MedicalRecordSystem.Data
{
    public class MedicalDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Diagnosis> Diagnoses { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;Database=MedicineBase;Trusted_Connection=True;TrustServerCertificate=True;",
                options => options.EnableRetryOnFailure(maxRetryCount: 3));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>()
        .HasMany(p => p.Appointments)
        .WithOne(a => a.Patient)
        .HasForeignKey(a => a.PatientId)
        .OnDelete(DeleteBehavior.Restrict); // Меняем на Restrict

            // Patient -> Diagnoses
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Diagnoses)
                .WithOne(d => d.Patient)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Patient -> MedicalHistories
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.MedicalHistories)
                .WithOne(m => m.Patient)
                .HasForeignKey(m => m.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor -> Appointments
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Appointments)
                .WithOne(a => a.Doctor)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor -> Diagnoses
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Diagnoses)
                .WithOne(di => di.Doctor)
                .HasForeignKey(di => di.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor -> MedicalHistories
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.MedicalHistories)
                .WithOne(m => m.Doctor)
                .HasForeignKey(m => m.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Diagnosis -> Prescriptions
            modelBuilder.Entity<Diagnosis>()
                .HasMany(d => d.Prescriptions)
                .WithOne(p => p.Diagnosis)
                .HasForeignKey(p => p.DiagnosisId)
                .OnDelete(DeleteBehavior.Cascade); // Оставляем каскадное удаление рецептов при удалении диагноза
        }
    }
}
