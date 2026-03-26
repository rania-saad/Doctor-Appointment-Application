using DoctorAppointment.Domain.Enum;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class User : IdentityUser<string>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [StringLength(20)]
        [Column("mobile_number")]
        public string MobileNumber { get; set; }

        [Required]
        [StringLength(255)]
        [Column("name")]
        public string Name { get; set; }

        [Column("birthdate", TypeName = "date")]
        public DateTime? Birthdate { get; set; }

        [StringLength(500)]
        [Column("profile_photo")]
        public string? ProfilePhoto { get; set; }

        [Column("latitude")]
        public double? Latitude { get; set; }

        [Column("longitude")]
        public double? Longitude { get; set; }

        [Required]
        [Column("user_type")]
        public UserType UserType { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("notifications_enabled")]
        public bool NotificationsEnabled { get; set; } = true;

        [Column("email_verified_at")]
        public DateTime? EmailVerifiedAt { get; set; }

        // Navigation Properties
        public virtual Doctor? Doctor { get; set; }
        public virtual Patient? Patient { get; set; }
        public virtual ICollection<Otp>? Otps { get; set; }
        public virtual ICollection<Notification>? Notifications { get; set; }
        public virtual ICollection<PaymentMethod>? PaymentMethods { get; set; }
        public virtual ICollection<SystemLog>? SystemLogs { get; set; }
    }
}