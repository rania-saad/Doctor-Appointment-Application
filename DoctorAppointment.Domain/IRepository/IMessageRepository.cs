using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoctorAppointment.Domain.Models;

namespace DoctorAppointment.Domain.IRepository
{
    public interface IMessageRepository : IGenericRepository<Message>
    {
        Task<IEnumerable<Message>> GetConversationMessagesAsync(string conversationId, int pageNumber, int pageSize);
        Task<int> GetUnreadMessageCountAsync(string conversationId, string userId);
        Task<IEnumerable<Message>> GetUnreadMessagesAsync(string conversationId, string userId);
        Task MarkMessagesAsReadAsync(List<string> messageIds, string userId);
        Task MarkMessageAsSeenAsync(string messageId);
        Task<Message?> GetMessageWithConversationAsync(string messageId);
        Task<bool> DeleteMessageAsync(string messageId, string userId);
        Task<IEnumerable<Message>> SearchMessagesAsync(string conversationId, string searchTerm);
        Task<Message?> GetLatestMessageInConversationAsync(string conversationId);
    }
}
