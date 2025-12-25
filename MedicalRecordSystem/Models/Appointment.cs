using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalRecordSystem.Models
{
    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        [Column("AppointmentID")]
        public int Id { get; set; }

        [Column("PatientID")]
        public int PatientId { get; set; }

        [Column("DoctorID")]
        public int DoctorId { get; set; }

        [Column("AppointmentDate")]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [Column("Status")]
        [MaxLength(20)]
        public string Status { get; set; }

        [Column("Notes")]
        [MaxLength(500)]
        public string Notes { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }
    }
}
