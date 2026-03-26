using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DoctorAppointment.Domain.Enum;
namespace DoctorAppointment.Domain.Models
{
    /// <summary>
    /// Message entity for chat/messaging system
    /// Represents a single message in a conversation between a sender and receiver
    /// </summary>
    [Table("messages")]
    public class Message : AuditableEntity
    {
        [Required]
        [Column("conversation_id")]
        public string ConversationId { get; set; }

        [Required]
        [Column("content", TypeName = "text")]
        public string Content { get; set; } = string.Empty;

        [Column("message_type")]
        public MessageType MessageType { get; set; } = MessageType.Text;

        [Required]
        [Column("sender_id")]
        public string SenderId { get; set; }

        [Required]
        [Column("receiver_id")]
        public string ReceiverId { get; set; }


        [Column("is_seen")]
        public bool IsSeen { get; set; } = false;

        [Column("seen_at")]
        public DateTime? SeenAt { get; set; }

        [Column("is_read")]
        public bool IsRead { get; set; } = false;


        [Column("read_at")]
        public DateTime? ReadAt { get; set; }

        [Column("is_favorite")]
        public bool IsFavorite { get; set; } = false;

        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }



        // NAVIGATION PROPERTIES - Only to Conversation, not to User
        [ForeignKey(nameof(ConversationId))]
        public virtual Conversation? Conversation { get; set; }

        // NO navigation to User (Sender/Receiver)
        // Just store the foreign keys above
        // If you need user info, query it separately or include it explicitly

        // HELPER PROPERTIES



    }

}