using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalRecordSystem.Models
{
    [Table("Doctors")]
    public class Doctor
    {
        [Key]
        [Column("DoctorID")]
        public int Id { get; set; }

        [Required]
        [Column("Name")]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [Column("LastName")]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [Column("Specialty")]
        [MaxLength(50)]
        public string Specialization { get; set; }

        [Required]
        [Column("Phone")]
        [MaxLength(15)]
        public string Phone { get; set; }

        [Column("RoomNumber")]
        [MaxLength(10)]
        public string RoomNumber { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
        public virtual ICollection<Diagnosis> Diagnoses { get; set; }
        public virtual ICollection<MedicalHistory> MedicalHistories { get; set; }
    }
}
