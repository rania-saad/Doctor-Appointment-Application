using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class PatientFavorite : AuditableEntity
    {
        [Required]
        [Column("patient_id")]
        public string PatientId { get; set; }

        [Required]
        [Column("doctor_id")]
        public string DoctorId { get; set; }

        // Navigation Properties
        //[ForeignKey("PatientId")]
        //public virtual Patient Patient { get; set; }

        //[ForeignKey("DoctorId")]
        //public virtual Doctor Doctor { get; set; }
    }
}
