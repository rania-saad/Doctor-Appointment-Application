using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class Conversation : AuditableEntity
    {
        [Required]
        [Column("patient_id")]
        public string PatientId { get; set; }

        [Required]
        [Column("doctor_id")]
        public string DoctorId { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("last_message_at")]
        public DateTime? LastMessageAt { get; set; }

        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;
        [Column("deleted_at")]

        public DateTime? DeletedAt { get; set; }


        // Navigation Properties
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }


        public virtual ICollection<Message> Messages { get; set; }
    }
}
