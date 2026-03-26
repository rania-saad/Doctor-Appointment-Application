using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.DTOs.Chatting.Conversation
{
    public class CreateConversationDto
    {
        public string PatientId { get; set; }
        public string DoctorId { get; set; }
        public string InitialMessage { get; set; }
    }
}
