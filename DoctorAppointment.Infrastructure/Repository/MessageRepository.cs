
using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using DoctorAppointment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoctorAppointment.Infrastructure.Repository
{
    public class MessageRepository : GenericRepository<Message>, IMessageRepository
    {
        public MessageRepository(HealthcareDbContext context, ILogger<GenericRepository<Message>> logger) : base(context, logger) { }

        public async Task<IEnumerable<Message>> GetConversationMessagesAsync(string conversationId, int pageNumber, int pageSize)
        {
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId && !m.IsDeleted)
                .OrderByDescending(m => m.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetUnreadMessageCountAsync(string conversationId, string userId)
        {
            return await _context.Messages
                .CountAsync(m =>
                    m.ConversationId == conversationId &&
                    m.ReceiverId == userId &&
                    !m.IsRead &&
                    !m.IsDeleted);
        }

        public async Task<IEnumerable<Message>> GetUnreadMessagesAsync(string conversationId, string userId)
        {
            return await _context.Messages
                .Where(m =>
                    m.ConversationId == conversationId &&
                    m.ReceiverId == userId &&
                    !m.IsRead &&
                    !m.IsDeleted)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task MarkMessagesAsReadAsync(List<string> messageIds, string userId)
        {
            var messages = await _context.Messages
                .Where(m => messageIds.Contains(m.Id) && m.ReceiverId == userId)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
                message.ReadAt = DateTime.UtcNow;
            }
        }

        public async Task MarkMessageAsSeenAsync(string messageId)
        {
            var message = await GetByIdAsync(messageId);
            if (message != null)
            {
                message.IsSeen = true;
                message.SeenAt = DateTime.UtcNow;
                await UpdateAsync(message);
            }
        }

        public async Task<Message?> GetMessageWithConversationAsync(string messageId)
        {
            return await _context.Messages
                .Include(m => m.Conversation)
                .FirstOrDefaultAsync(m => m.Id == messageId);
        }

        public async Task<bool> DeleteMessageAsync(string messageId, string userId)
        {
            var message = await GetByIdAsync(messageId);
            if (message == null || message.SenderId != userId)
                return false;

            message.IsDeleted = true;
            message.DeletedAt = DateTime.UtcNow;
            await UpdateAsync(message);
            return true;
        }

        public async Task<IEnumerable<Message>> SearchMessagesAsync(string conversationId, string searchTerm)
        {
            return await _context.Messages
                .Where(m =>
                    m.ConversationId == conversationId &&
                    !m.IsDeleted &&
                    m.Content.Contains(searchTerm))
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<Message?> GetLatestMessageInConversationAsync(string conversationId)
        {
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId && !m.IsDeleted)
                .OrderByDescending(m => m.CreatedAt)
                .FirstOrDefaultAsync();
        }
    }
}