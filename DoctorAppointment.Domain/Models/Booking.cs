using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class Booking : AuditableEntity
    {
        [Required]
        [Column("patient_id")]
        public string PatientId { get; set; }

        [Required]
        [Column("doctor_id")]
        public string DoctorId { get; set; }

        [Required]
        [Column("booking_datetime")]
        public DateTime BookingDatetime { get; set; }

        [Required]
        [Column("payment_method")]
        public PaymentMethodType? PaymentMethod { get; set; }

        [Required]
        [Column("status")]
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        [Required]
        [Column("amount", TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [StringLength(255)]
        [Column("payment_transaction_id")]
        public string? PaymentTransactionId { get; set; }

        [Required]
        [Column("payment_status")]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        [Column("cancellation_reason", TypeName = "text")]
        public string? CancellationReason { get; set; }

        [Column("confirmed_at")]
        public DateTime? ConfirmedAt { get; set; }

        [Column("cancelled_at")]
        public DateTime? CancelledAt { get; set; }

        [Column("completed_at")]
        public DateTime? CompletedAt { get; set; }

        // Navigation Properties
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }

        public virtual DoctorReview DoctorReview { get; set; }
        public virtual Payment Payment { get; set; }
        public virtual ICollection<Deposit> Deposites { get; set; }
    }
}
