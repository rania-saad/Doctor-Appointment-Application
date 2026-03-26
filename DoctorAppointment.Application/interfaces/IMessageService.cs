

using DoctorAppointment.Application.DTOs.Chatting.MessageDTO;
using DoctorAppointment.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.Interfaces
{
    public interface IMessageService
    {
        Task<Message> SendMessageAsync(SendMessageDto dto, string senderId);
        Task<IEnumerable<Message>> GetConversationMessagesAsync(
            string conversationId,
            string currentUserId,
            int pageNumber = 1,
            int pageSize = 50);

        Task <Message> GetMessageByIdAsync(string messageId);

        Task MarkMessagesAsReadAsync(List<string> messageIds, string userId);
        Task MarkMessageAsSeenAsync(string messageId, string userId);
        Task DeleteMessageAsync(string messageId, string userId);
        Task<int> GetUnreadMessageCountAsync(string conversationId, string userId);
        Task<IEnumerable<Message>> SearchMessagesAsync(
            string conversationId,
            string searchTerm,
            string currentUserId);

        Task ToggleFavoriteAsync(string messageId, string userId);
    }
}
