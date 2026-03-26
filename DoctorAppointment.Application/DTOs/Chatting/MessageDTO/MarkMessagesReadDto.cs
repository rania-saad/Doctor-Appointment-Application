using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.DTOs.Chatting.MessageDTO
{
    public class MarkMessagesReadDto
    {
        public List<string> MessageIds { get; set; } = new();
    }
}
