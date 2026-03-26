using DoctorAppointment.Application.DTOs.Chatting.MessageDTO;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IConversationRepository _conversationRepository;
        private readonly ILogger<ConversationService> _logger;

        public MessageService(IMessageRepository messageRepository, ILogger<ConversationService> logger, IConversationRepository conversationRepository)
        {
            _logger = logger;
            _messageRepository =  messageRepository;
            _conversationRepository= conversationRepository;
        }
        public async Task<Message> GetMessageByIdAsync(string messageId)
        {
            return await _messageRepository.GetByIdAsync(messageId);
        }
        public async Task<Message> SendMessageAsync(SendMessageDto dto, string senderId)
        {
            var conversation = await _conversationRepository.GetByIdAsync(dto.ConversationId);
            if (conversation == null)
                throw new Exception("Conversation not found");

            // تأكد إن المرسل جزء من المحادثة
            if (conversation.PatientId != senderId && conversation.DoctorId != senderId)
                throw new UnauthorizedAccessException("Sender not part of conversation");

            // حدد المستقبل تلقائيًا (الشخص الآخر)
            if (conversation.PatientId != dto.ReceiverId && conversation.DoctorId != dto.ReceiverId)
            {
                _logger.LogInformation("Reviever  not part of conversation");
            }
            // حدد المستقبل تلقائيًا (الشخص الآخر)
            string receiverId = conversation.PatientId == senderId ? conversation.DoctorId : conversation.PatientId;

            var message = new Message
            {
                ConversationId = dto.ConversationId,
                Content = dto.Content,
                MessageType = dto.MessageType,
                SenderId = senderId,
                ReceiverId = receiverId,
                CreatedAt = DateTime.UtcNow
            };

            await _messageRepository.AddAsync(message);
            return message;

        }


        public async Task<IEnumerable<Message>> GetConversationMessagesAsync(
            string conversationId,
            string currentUserId,
            int pageNumber = 1,
            int pageSize = 50)
        {
            return await _messageRepository
                .GetConversationMessagesAsync(conversationId, pageNumber, pageSize);
        }

        public async Task MarkMessagesAsReadAsync(List<string> messageIds, string userId)
        {
            await _messageRepository.MarkMessagesAsReadAsync(messageIds, userId);
        }

        public async Task MarkMessageAsSeenAsync(string messageId, string userId)
        {
            var message = await _messageRepository.GetByIdAsync(messageId);


            if (message == null || message.ReceiverId != userId)
                throw new UnauthorizedAccessException("Not allowed");

            message.IsSeen = true;
            message.SeenAt = DateTime.UtcNow;

            await _messageRepository.UpdateAsync(message);
        }

        public async Task DeleteMessageAsync(string messageId, string userId)
        {
            var deleted = await _messageRepository.DeleteMessageAsync(messageId, userId);
            if (!deleted)
                throw new UnauthorizedAccessException("Cannot delete this message");



        }

        public async Task<int> GetUnreadMessageCountAsync(string conversationId, string userId)
        {
            return await _messageRepository
                .GetUnreadMessageCountAsync(conversationId, userId);
        }

        public async Task<IEnumerable<Message>> SearchMessagesAsync(
            string conversationId,
            string searchTerm,
            string currentUserId)
        {
            return await _messageRepository
                .SearchMessagesAsync(conversationId, searchTerm);
        }

        public async Task ToggleFavoriteAsync(string messageId, string userId)
        {
            var message = await _messageRepository.GetByIdAsync(messageId);

            if (message == null || message.SenderId != userId)
                throw new UnauthorizedAccessException("Not allowed");

            message.IsFavorite = !message.IsFavorite;
            await _messageRepository.UpdateAsync(message);
        }
    }
}
