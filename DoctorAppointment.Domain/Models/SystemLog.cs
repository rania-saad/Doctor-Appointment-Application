using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class SystemLog :   AuditableEntity
    {
        // ✅ Changed from string? to long? to match User.Id type
        [Column("user_id")]
        public string? UserId { get; set; }

        [Required]
        [Column("event_type")]
        public EventType EventType { get; set; }

        [Column("path")]
        public string Path { get; set; }

        [Column("action")]
        public string Action { get; set; }

        [Column("method")]
        public string Method { get; set; }

        [Column("status_code")]
        public int StatusCode { get; set; }

        [Column("request_body", TypeName = "text")]
        public string? RequestBody { get; set; }

        [Column("response_time_ms")]
        public int ResponseTimeMs { get; set; }

        [StringLength(500)]
        [Column("user_agent")]
        public string? UserAgent { get; set; }

        [StringLength(100)]
        [Column("correlation_id")]
        public string? CorrelationId { get; set; }

        [Required]
        [Column("description", TypeName = "text")]
        public string Description { get; set; }

        [Column("entity_id")]
        public string? EntityId { get; set; }

        [Column("entity_type")]
        public string EntityType { get; set; }

        [StringLength(45)]
        [Column("ip_address")]
        public string IpAddress { get; set; }

        // ✅ Removed - this doesn't make sense as a navigation property
        // [ForeignKey("UserId")]
        // public string? UserEmail { get; set; }

        // Navigation Property
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}