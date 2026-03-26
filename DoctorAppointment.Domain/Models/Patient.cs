using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointment.Domain.Models
{
    public class Patient 
    {
        [Key]
        [ForeignKey(nameof(User))]
        [Column("user_id")]
        public string UserId { get; set; }


        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;


        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        public virtual ICollection<PatientFavorite>? Favorites { get; set; }
        public virtual ICollection<SearchHistory>? SearchHistories { get; set; }
        public virtual ICollection<Booking>? Bookings { get; set; }
        public virtual ICollection<DoctorReview>? DoctorReviews { get; set; }
        public virtual ICollection<Payment>? Payments { get; set; }
        public virtual ICollection<Conversation>? Conversations { get; set; }

    }
}
