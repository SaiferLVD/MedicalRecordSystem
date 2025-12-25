using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalRecordSystem.Models
{
    [Table("Diagnoses")]
    public class Diagnosis
    {
        [Key]
        [Column("DiagnosisID")]
        public int Id { get; set; }

        [Column("PatientID")]
        public int PatientId { get; set; }

        [Column("DoctorID")]
        public int DoctorId { get; set; }

        [Column("DiagnosisDate")]
        public DateTime DiagnosisDate { get; set; }

        [Required]
        [Column("DiagnosisName")]
        [MaxLength(100)]
        public string DiagnosisName { get; set; }

        [Column("Description")]
        [MaxLength(500)]
        public string Description { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }

        public virtual ICollection<Prescription> Prescriptions { get; set; }
    }
}
