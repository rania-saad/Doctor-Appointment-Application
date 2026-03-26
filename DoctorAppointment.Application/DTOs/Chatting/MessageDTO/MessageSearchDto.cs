using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.DTOs.Chatting.MessageDTO
{
    public class MessageSearchDto
    {
        public string ConversationId { get; set; }
        public string SearchTerm { get; set; } = string.Empty;
    }
}
