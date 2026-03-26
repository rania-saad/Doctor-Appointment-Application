using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class PaymentMethod : AuditableEntity 
    {
        [Required]
        [Column("user_id")]
        public string UserId { get; set; }

        [Required]
        [Column("method_type")]
        public PaymentMethodType MethodType { get; set; }

        [Required]
        [Column("method_details")]
        public string MethodDetails { get; set; }

        [Column("is_default")]
        public bool IsDefault { get; set; } = false;

        // Navigation Property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
