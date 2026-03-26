using DoctorAppointment.Application.DTOs.Chatting.Conversation;
using DoctorAppointment.Application.DTOs.Chatting.MessageDTO;
using DoctorAppointment.Domain.Models;
using DoctorAppointment.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.DTOs.Chatting.ConversationDTO
{

    public class ConversationDetailDto
    {
        public string Id { get; set; }
        public string PatientId { get; set; }
        public string DoctorId { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string? PatientProfileImage { get; set; }
        public string? DoctorProfileImage { get; set; }

        public bool IsActive { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Message> Messages { get; set; }
    }
}
