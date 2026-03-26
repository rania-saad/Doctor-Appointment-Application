using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class Otp : AuditableEntity
    {
        [Required]
        [Column("user_id")]
        public string UserId { get; set; }

        [Required]
        [StringLength(10)]
        [Column("otp_code")]
        public string OtpCode { get; set; }

        [Required]
        [Column("otp_type")]
        public OtpType OtpType { get; set; }

        [Required]
        [Column("expires_at")]
        public DateTime ExpiresAt { get; set; }

        [Column("is_used")]
        public bool IsUsed { get; set; } = false;

        // Navigation Property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
