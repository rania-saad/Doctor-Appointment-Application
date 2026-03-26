using DoctorAppointment.Application.DTOs.Chatting;
using DoctorAppointment.Application.DTOs.Chatting.Conversation;
using DoctorAppointment.Application.DTOs.Chatting.ConversationDTO;
using DoctorAppointment.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.interfaces
{
    public interface IConversationService
    {
        Task<bool> IsUserInConversationAsync(string conversationId, string userId);

        Task<ConversationDto> CreateConversationAsync(CreateConversationDto dto, string currentUserId);
       // Task<ConversationDto?> GetOrCreateConversationAsync(long patientId, long doctorId, long currentUserId);
        Task<IEnumerable<ConversationDto>> GetUserConversationsAsync(string userId);
        Task<ConversationDetailDto?> GetConversationDetailsAsync(string conversationId, string currentUserId, int pageNumber = 1, int pageSize = 50);
        Task<bool> DeleteConversationAsync(string conversationId, string currentUserId);
        Task<int> GetUnreadConversationsCountAsync(string userId, bool isDoctor);
    }
}
