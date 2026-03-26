using DoctorAppointment.Application.DTOs.Chatting;
using DoctorAppointment.Application.DTOs.Chatting.Conversation;
using DoctorAppointment.Application.DTOs.Chatting.ConversationDTO;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using Microsoft.Extensions.Logging;
using DoctorAppointment.Application.interfaces;

namespace DoctorAppointment.Application.Services
{
    public class ConversationService : IConversationService
    {
        private readonly IConversationRepository _conversationRepository;
        private readonly ILogger<ConversationService> _logger;

        public ConversationService(
            IConversationRepository conversationRepository,
            ILogger<ConversationService> logger)
        {
            _conversationRepository = conversationRepository;
            _logger = logger;
        }
        public async Task<bool> IsUserInConversationAsync(string conversationId, string userId)
        {
            return await _conversationRepository
                .IsUserInConversationAsync(conversationId, userId);
        }

        public async Task<ConversationDto> CreateConversationAsync(CreateConversationDto dto, string currentUserId)
        {
            try
            {
                // Verify user is either the patient or doctor
                if (currentUserId != dto.PatientId && currentUserId != dto.DoctorId)
                {
                    throw new UnauthorizedAccessException("User cannot create conversation for other users");
                }

                // Check if conversation already exists
                var existingConversation = await _conversationRepository
                    .GetByParticipantsAsync(dto.PatientId, dto.DoctorId);

                if (existingConversation != null)
                {
                    _logger.LogInformation("Conversation already exists between Patient {PatientId} and Doctor {DoctorId}",
                        dto.PatientId, dto.DoctorId);
                    return MapToConversationDto(existingConversation);
                }

                // Create new conversation
                var conversation = new Conversation
                {
                    PatientId = dto.PatientId,
                    DoctorId = dto.DoctorId,
                    IsActive = true,
                    LastMessageAt = DateTime.UtcNow
                };

                var createdConversation = await _conversationRepository.AddAsync(conversation);
                var conv = await _conversationRepository.GetByParticipantsAsync(dto.PatientId, dto.DoctorId);
                _logger.LogInformation("Created new conversation {ConversationId} between Patient {PatientId} and Doctor {DoctorId}",
                    createdConversation.Id, dto.PatientId, dto.DoctorId);

                return MapToConversationDto(conv);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating conversation");
                throw;
            }
        }

        //public async Task<ConversationDto?> GetOrCreateConversationAsync(long patientId, long doctorId, long currentUserId)
        //{
        //    try
        //    {
        //        // Verify user is either the patient or doctor
        //        if (currentUserId != patientId && currentUserId != doctorId)
        //        {
        //            throw new UnauthorizedAccessException("User cannot access this conversation");
        //        }

        //        var conversation = await _conversationRepository
        //            .GetConversationByParticipantsAsync(patientId, doctorId);

        //        if (conversation != null)
        //        {
        //            return MapToConversationDto(conversation);
        //        }

        //        // Create new conversation
        //        var createDto = new CreateConversationDto
        //        {
        //            PatientId = patientId,
        //            DoctorId = doctorId
        //        };

        //        return await CreateConversationAsync(createDto, currentUserId);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error getting or creating conversation");
        //        throw;
        //    }
        //}

        public async Task<IEnumerable<ConversationDto>> GetUserConversationsAsync(string userId )
        {
            try
            {
                var conversations = await _conversationRepository
                    .GetUserConversationsAsync(userId);

                return conversations.Select(MapToConversationDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversations for user {UserId}", userId);
                throw;
            }
        }

        public async Task<ConversationDetailDto?> GetConversationDetailsAsync(
            string conversationId,
            string currentUserId,
            int pageNumber = 1,
            int pageSize = 50)
        {
            try
            {
                // Verify user has access to this conversation
                var hasAccess = await _conversationRepository
                    .IsUserInConversationAsync(conversationId, currentUserId);

                if (!hasAccess)
                {
                    throw new UnauthorizedAccessException("User does not have access to this conversation");
                }

                var conversation = await _conversationRepository
                    .GetByIdWithMessagesAsync(conversationId);

                if (conversation == null)
                {
                    return null;
                }

                // Get total message count
                var totalMessages = await _conversationRepository
                    .CountAsync(c => c.Id == conversationId);

                var dto = new ConversationDetailDto
                {
                    Id = conversation.Id,
                    PatientId = conversation.PatientId,
                    DoctorId = conversation.DoctorId,

                    PatientName = conversation.Patient?.User?.Name ?? string.Empty,
                    PatientProfileImage = conversation.Patient?.User?.ProfilePhoto,
                    DoctorName = conversation.Doctor?.User?.Name ?? string.Empty,
                    DoctorProfileImage = conversation.Doctor?.User?.ProfilePhoto,
                    IsActive = conversation.IsActive,
                    LastMessageAt = conversation.LastMessageAt,
                    CreatedAt = conversation.CreatedAt,
                    Messages = conversation.Messages?.OrderBy(m => m.CreatedAt).ToList() ?? new List<Message>(),
                    
                };

                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversation details for {ConversationId}", conversationId);
                throw;
            }
        }

        public async Task<bool> DeleteConversationAsync(string conversationId, string currentUserId)
        {
            try
            {
                // Verify user has access to this conversation
                var hasAccess = await _conversationRepository
                    .IsUserInConversationAsync(conversationId, currentUserId);

                if (!hasAccess)
                {
                    throw new UnauthorizedAccessException("User does not have access to this conversation");
                }

                await _conversationRepository.MarkConversationAsDeletedAsync(conversationId);
                _logger.LogInformation("User {UserId} deleted conversation {ConversationId}",
                    currentUserId, conversationId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting conversation {ConversationId}", conversationId);
                throw;
            }
        }

        public async Task<int> GetUnreadConversationsCountAsync(string userId, bool isDoctor)
        {
            try
            {
                return await _conversationRepository
                    .GetUnreadConversationsCountAsync(userId, isDoctor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread conversations count for user {UserId}", userId);
                throw;
            }
        }

        private ConversationDto MapToConversationDto(Conversation conversation)
        {
            var lastMessage = conversation.Messages?
                .OrderByDescending(m => m.CreatedAt)
                .FirstOrDefault();

            return new ConversationDto
            {
                Id = conversation.Id,
                PatientId = conversation.PatientId,
                DoctorId = conversation.DoctorId,
                PatientName = conversation.Patient?.User?.Name ?? string.Empty,
                PatientProfilePhoto = conversation.Patient?.User?.ProfilePhoto,
                DoctorName = conversation.Doctor?.User?.Name ?? string.Empty,
                DoctorProfilePhoto = conversation.Doctor?.User?.ProfilePhoto,
                IsActive = conversation.IsActive,
                LastMessageAt = conversation.LastMessageAt,
                LastMessage = lastMessage?.Content,
                UnreadMessageCount = conversation.Messages?.Count(m => !m.IsRead) ?? 0,
                CreatedAt = conversation.CreatedAt
            };
        }

    }
}