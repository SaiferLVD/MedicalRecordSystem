using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalRecordSystem.Models
{
    [Table("Prescriptions")]
    public class Prescription
    {
        [Key]
        [Column("PrescriptionID")]
        public int Id { get; set; }

        [Column("DiagnosisID")]
        public int DiagnosisId { get; set; }

        [Required]
        [Column("Medication")]
        [MaxLength(100)]
        public string Medication { get; set; }

        [Required]
        [Column("Dosage")]
        [MaxLength(50)]
        public string Dosage { get; set; }

        [Required]
        [Column("Duration")]
        [MaxLength(50)]
        public string Duration { get; set; }

        [Column("Instructions")]
        [MaxLength(500)]
        public string Instructions { get; set; }

        [Column("PrescriptionDate")]
        public DateTime PrescriptionDate { get; set; }

        [ForeignKey("DiagnosisId")]
        public virtual Diagnosis Diagnosis { get; set; }
    }
}
