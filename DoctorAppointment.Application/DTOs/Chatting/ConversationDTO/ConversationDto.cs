using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.DTOs.Chatting
{
    public class ConversationDto
    {
        public string Id { get; set; }
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public string? PatientProfilePhoto { get; set; }
        public string DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string? DoctorProfilePhoto { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public string LastMessage { get; set; }
        public int UnreadMessageCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
