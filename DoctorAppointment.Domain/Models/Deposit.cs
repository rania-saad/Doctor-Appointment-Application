using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class Deposit : AuditableEntity
    {
        [Required]
        [Column("booking_id")]
        public string BookingId { get; set; }

        [Required]
        [Column("raised_by_user_id")]
        public string RaisedByUserId { get; set; }

        [Required]
        [Column("reason", TypeName = "text")]
        public string Reason { get; set; }

        [Required]
        [Column("status")]
        public DisputeStatus Status { get; set; } = DisputeStatus.Open;

        [Column("resolution", TypeName = "text")]
        public string Resolution { get; set; }

        [Column("resolved_by_admin_id")]
        public long? ResolvedByAdminId { get; set; }

        [Column("resolved_at")]
        public DateTime? ResolvedAt { get; set; }

        // Navigation Properties
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }

        [ForeignKey("RaisedByUserId")]
        public virtual User RaisedByUser { get; set; }
    }
}
