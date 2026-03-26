using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class Notification : AuditableEntity
    {
        [Required]
        [Column("user_id")]
        public string UserId { get; set; }

        [Required]
        [Column("notification_type")]
        public NotificationType NotificationType { get; set; }

        [Required]
        [StringLength(255)]
        [Column("title")]
        public string Title { get; set; }

        [Required]
        [Column("message", TypeName = "text")]
        public string Message { get; set; }


        [Column("is_read")]
        public bool IsRead { get; set; } = false;

        [Column("read_at")]
        public DateTime? ReadAt { get; set; }

        // Navigation Property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
