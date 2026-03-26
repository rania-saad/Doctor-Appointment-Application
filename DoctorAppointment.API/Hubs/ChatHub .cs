using DoctorAppointment.Application.DTOs.Chatting.MessageDTO;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace DoctorAppointment.API.Hubs
{
    public class ChatHub : Hub 
    {
        private readonly IMessageService _messageService;
        private readonly IConversationService _conversationService;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(
            IMessageService messageService,
            IConversationService conversationService,
            ILogger<ChatHub> logger)
        {
            _messageService = messageService;
            _conversationService = conversationService;
            _logger = logger;
        }


        // Called when client connects
        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

            _logger.LogInformation("User {UserId} connected with ConnectionId {ConnectionId}",
                userId, Context.ConnectionId);

            await base.OnConnectedAsync();
        }

        // Called when client disconnects
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");

            _logger.LogInformation("User {UserId} disconnected", userId);

            await base.OnDisconnectedAsync(exception);
        }

        // Join a conversation room
        public async Task JoinConversation(string conversationId)
        {
            var userId = GetUserId();

            // Verify user has access to this conversation
            var hasAccess = await _conversationService.IsUserInConversationAsync(conversationId, userId);
            if (!hasAccess)
            {
                throw new HubException("You don't have access to this conversation");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");

            _logger.LogInformation("User {UserId} joined conversation {ConversationId}",
                userId, conversationId);
        }

        // Leave a conversation room
        public async Task LeaveConversation(string conversationId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");

            var userId = GetUserId();
            _logger.LogInformation("User {UserId} left conversation {ConversationId}",
                userId, conversationId);
        }

        // Send a message
        public async Task SendMessage(SendMessageDto dto)
        {
            try
            {
                var senderId = GetUserId();

                // Send message through service
                await _messageService.SendMessageAsync(dto, senderId);

                // Get the created message
                var messages = await _messageService.GetConversationMessagesAsync(
                    dto.ConversationId, senderId, 1, 1);
                var message = messages.FirstOrDefault();

                if (message != null)
                {
                    // Notify all users in the conversation
                    await Clients.Group($"conversation_{dto.ConversationId}")
                        .SendAsync("ReceiveMessage", new
                        {
                            message.Id,
                            message.ConversationId,
                            message.SenderId,
                            message.ReceiverId,
                            message.Content,
                            message.MessageType,
                            message.CreatedAt,
                            message.IsRead,
                            message.IsSeen
                        });

                    // Notify receiver specifically
                    await Clients.Group($"user_{message.ReceiverId}")
                        .SendAsync("NewMessageNotification", new
                        {
                            ConversationId = dto.ConversationId,
                            SenderId = senderId,
                            MessagePreview = message.Content.Length > 50
                                ? message.Content.Substring(0, 50) + "..."
                                : message.Content
                        });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message");
                throw new HubException("Failed to send message");
            }
        }

        // Mark messages as read
        public async Task MarkAsRead(string conversationId, List<string> messageIds)
        {
            try
            {
                var userId = GetUserId();
                await _messageService.MarkMessagesAsReadAsync(messageIds, userId);

                // Notify the sender that messages were read
                await Clients.Group($"conversation_{conversationId}")
                    .SendAsync("MessagesRead", new { MessageIds = messageIds, ReadBy = userId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking messages as read");
                throw new HubException("Failed to mark messages as read");
            }
        }

        // Mark message as seen
        public async Task MarkAsSeen(string messageId)
        {
            try
            {
                var userId = GetUserId();
                await _messageService.MarkMessageAsSeenAsync(messageId, userId);

                var message = await _messageService.GetMessageByIdAsync(messageId);
                if (message != null)
                {
                    await Clients.Group($"conversation_{message.ConversationId}")
                        .SendAsync("MessageSeen", new { MessageId = messageId, SeenBy = userId });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message as seen");
                throw new HubException("Failed to mark message as seen");
            }
        }

        // User is typing indicator
        public async Task UserTyping( string conversationId, bool isTyping)
        {
            var userId = GetUserId();

            await Clients.GroupExcept($"conversation_{conversationId}", Context.ConnectionId)
                .SendAsync("UserTyping", new { UserId = userId, IsTyping = isTyping });
        }

        // Helper method to get current user ID
        private string GetUserId()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                throw new HubException("User not authenticated");
            }

            return userId;
        }




    }
}
