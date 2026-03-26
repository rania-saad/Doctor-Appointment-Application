using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class Payment : AuditableEntity
    {
        [Required]
        [Column("booking_id")]
        public string BookingId { get; set; }

        [Required]
        [Column("patient_id")]
        public string PatientId { get; set; }

        [Required]
        [Column("doctor_id")]
        public string DoctorId { get; set; }

        [Required]
        [Column("amount", TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required]
        [Column("payment_method")]
        public PaymentMethodType PaymentMethod { get; set; }

        [Required]
        [Column("status")]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [StringLength(255)]
        [Column("transaction_id")]
        public string TransactionId { get; set; }

        [Column("payment_details", TypeName = "text")]
        public string PaymentDetails { get; set; }

        [Column("processed_at")]
        public DateTime? ProcessedAt { get; set; }

        // Navigation Properties
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }
    }
}
