using DoctorAppointment.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DoctorAppointment.Domain.Models
{
    public class Doctor
    {
        [Key]
        [ForeignKey(nameof(User))]
        [Column("user_id")]
        public string UserId { get; set; }   // PK = FK

        [Required]
        [StringLength(255)]
        [Column("specialty")]
        public string Specialty { get; set; }

        [Required]
        [StringLength(100)]
        [Column("license_number")]
        public string LicenseNumber { get; set; }

        [Column("bio", TypeName = "text")]
        public string? Bio { get; set; }

        [StringLength(500)]
        [Column("clinic_address")]
        public string? ClinicAddress { get; set; }

        [Required]
        [Column("clinic_latitude")]
        public double ClinicLatitude { get; set; }

        [Required]
        [Column("clinic_longitude")]
        public double ClinicLongitude { get; set; }

        [Required]
        [Column("session_price", TypeName = "decimal(10,2)")]
        public decimal SessionPrice { get; set; }

        [Required]
        [Column("status")]
        public DoctorStatus Status { get; set; } = DoctorStatus.Pending;

        [Column("approved_at")]
        public DateTime? ApprovedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User User { get; set; }

        public ICollection<DoctorAvailability>? Availabilities { get; set; }
        public ICollection<DoctorReview>? Reviews { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<Payment>? Payments { get; set; }
        public ICollection<PatientFavorite>? FavoritedBy { get; set; }
        public ICollection<Conversation>? Conversations { get; set; }
    }
}
