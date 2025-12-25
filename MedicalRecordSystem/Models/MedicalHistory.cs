using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalRecordSystem.Models
{
    [Table("MedicalHistories")]
    public class MedicalHistory
    {
        [Key]
        [Column("HistoryID")]
        public int Id { get; set; }

        [Column("PatientID")]
        public int PatientId { get; set; }

        [Column("RecordDate")]
        public DateTime RecordDate { get; set; }

        [Required]
        [Column("RecordType")]
        [MaxLength(50)]
        public string RecordType { get; set; }

        [Required]
        [Column("Description")]
        [MaxLength(1000)]
        public string Description { get; set; }

        [Column("DoctorID")]
        public int? DoctorId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }
    }
}
