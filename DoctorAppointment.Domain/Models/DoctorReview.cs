using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class DoctorReview : BaseEntity
    {
        [Required]
        [Column("doctor_id")]
        public string DoctorId { get; set; }

        [Required]
        [Column("patient_id")]
        public string PatientId { get; set; }

        [Required]
        [Column("booking_id")]
        public string BookingId { get; set; }

        [Required]
        [Range(1, 5)]
        [Column("rating")]
        public int Rating { get; set; }

        [Column("comment", TypeName = "text")]
        public string Comment { get; set; }

        [Column("doctor_notified")]
        public bool DoctorNotified { get; set; } = false;

        // Navigation Properties
        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }
    }
}
