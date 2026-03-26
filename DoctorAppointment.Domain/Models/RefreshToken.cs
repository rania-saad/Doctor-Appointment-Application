using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    [Table("refresh_tokens")]
    public class RefreshToken
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }

        [Required]
        [Column("user_id")]
        public string UserId { get; set; }

        [Required]
        [StringLength(500)]
        [Column("token")]
        public string Token { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Column("token_hash")]
        public string TokenHash { get; set; } = string.Empty;

        [Required]
        [Column("expires_at")]
        public DateTime ExpiresAt { get; set; }

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("revoked_at")]
        public DateTime? RevokedAt { get; set; }

        [StringLength(50)]
        [Column("revoked_by_ip")]
        public string? RevokedByIp { get; set; }

        [StringLength(500)]
        [Column("replaced_by_token")]
        public string? ReplacedByToken { get; set; }

        [Required]
        [StringLength(50)]
        [Column("created_by_ip")]
        public string CreatedByIp { get; set; } = string.Empty;

        [StringLength(500)]
        [Column("device_info")]
        public string? DeviceInfo { get; set; }

        /// <summary>
        /// Computed property: Token is active if it hasn't been revoked and hasn't expired
        /// NOTE: This is NOT persisted in the database - calculated at application level
        /// </summary>
        [NotMapped]
        public bool IsActive => RevokedAt == null && !IsExpired;

        /// <summary>
        /// Checks if token has expired (not mapped to database)
        /// </summary>
        [NotMapped]
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        /// <summary>
        /// Checks if token has been revoked (not mapped to database)
        /// </summary>
        [NotMapped]
        public bool IsRevoked => RevokedAt.HasValue;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        /// <summary>
        /// Gets the token status summary
        /// </summary>
        [NotMapped]
        public string Status
        {
            get
            {
                if (IsRevoked)
                    return "Revoked";
                if (IsExpired)
                    return "Expired";
                return "Active";
            }
        }

        /// <summary>
        /// Gets remaining days until expiration
        /// </summary>
        [NotMapped]
        public int DaysUntilExpiration
        {
            get
            {
                var remaining = (ExpiresAt - DateTime.UtcNow).TotalDays;
                return Math.Max(0, (int)remaining);
            }
        }
    }
}