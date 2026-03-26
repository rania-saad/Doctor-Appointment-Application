using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoctorAppointment.Domain.Enum;

namespace DoctorAppointment.Application.DTOs.Chatting.MessageDTO
{
    public class MessageDto
    {
        public string Id { get; set; }
        public string ConversationId { get; set; }
        public string Content { get; set; } = string.Empty;
        public MessageType MessageType { get; set; }
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string? SenderProfileImage { get; set; }
        public bool IsSeen { get; set; }
        public DateTime? SeenAt { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeSinceSent { get; set; } = string.Empty;
    }
}
