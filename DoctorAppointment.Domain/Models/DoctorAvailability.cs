using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class DoctorAvailability : AuditableEntity
    {
        [Required]
        [Column("doctor_id")]
        public string DoctorId { get; set; }

        [Required]
        [Column("available_date", TypeName = "date")]
        public DateTime AvailableDate { get; set; }

        [Required]
        [Column("start_time", TypeName = "time")]
        public TimeSpan StartTime { get; set; }

        [Required]
        [Column("end_time", TypeName = "time")]
        public TimeSpan EndTime { get; set; }

        [Column("is_available")]
        public bool IsAvailable { get; set; } = true;

        // Navigation Property
        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }
    }
}
