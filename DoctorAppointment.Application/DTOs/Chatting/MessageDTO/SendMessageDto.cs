using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoctorAppointment.Domain.Enum;

namespace DoctorAppointment.Application.DTOs.Chatting.MessageDTO
{
    public class SendMessageDto
    {
        public string ConversationId { get; set; }
        public string Content { get; set; } = string.Empty;
        public MessageType MessageType { get; set; } = MessageType.Text;
        public string ReceiverId { get; set; }
    }
}
