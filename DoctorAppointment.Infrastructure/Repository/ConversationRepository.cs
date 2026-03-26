//using DoctorAppointment.Domain.IRepository;
//using DoctorAppointment.Domain.Models;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;

//namespace DoctorAppointment.Infrastructure.Repository
//{
//    public class ConversationRepository : GenericRepository<Conversation>, IConversationRepository
//    {
//        public ConversationRepository(
//            HealthcareDbContext context,
//            ILogger<ConversationRepository> logger)
//            : base(context, logger)
//        {
//        }

//        public async Task<Conversation?> GetConversationByParticipantsAsync(string patientId, string doctorId)
//        {
//            try
//            {
//                return await _dbSet
//                    .Include(c => c.Patient)
//                       .ThenInclude(p => p.User)
//                    .Include(c => c.Doctor)
//                       .ThenInclude(d => d.User)
//                    .Where(c => !c.IsDeleted)
//                    .FirstOrDefaultAsync(c => c.PatientId == patientId && c.DoctorId == doctorId);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting conversation between Patient {PatientId} and Doctor {DoctorId}",
//                    patientId, doctorId);
//                throw;
//            }
//        }

//        public async Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId, bool isDoctor)
//        {
//            try
//            {
//                var query = _dbSet
//                     .Include(c => c.Patient)
//                       .ThenInclude(p => p.User)
//                    .Include(c => c.Doctor)
//                       .ThenInclude(d => d.User)
//                    .Where(c => !c.IsDeleted);

//                if (isDoctor)
//                {
//                    query = query.Where(c => c.DoctorId == userId);
//                }
//                else
//                {
//                    query = query.Where(c => c.PatientId == userId);
//                }

//                return await query
//                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
//                    .ToListAsync();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting conversations for user {UserId}, IsDoctor: {IsDoctor}",
//                    userId, isDoctor);
//                throw;
//            }
//        }

//        public async Task<Conversation?> GetConversationWithMessagesAsync(
//            string conversationId,
//            int pageNumber = 1,
//            int pageSize = 50)
//        {
//            try
//            {
//                var conversation = await _dbSet

//                    .FirstOrDefaultAsync(c => c.Id == conversationId);

//                if (conversation != null)
//                {
//                    // Load paginated messages separately
//                    await _context.Entry(conversation)
//                        .Collection(c => c.Messages)
//                        .Query()
//                        .OrderByDescending(m => m.CreatedAt)
//                        .Skip((pageNumber - 1) * pageSize)
//                        .Take(pageSize)
//                        .LoadAsync();
//                }

//                return conversation;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting conversation {ConversationId} with messages", conversationId);
//                throw;
//            }
//        }

//        public async Task<bool> IsUserInConversationAsync(string conversationId, string userId)
//        {
//            try
//            {
//                return await _dbSet
//                    .Where(c => !c.IsDeleted)
//                    .AnyAsync(c => c.Id == conversationId &&
//                                  (c.PatientId == userId || c.DoctorId == userId));
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error checking if user {UserId} is in conversation {ConversationId}",
//                    userId, conversationId);
//                throw;
//            }
//        }

//        public async Task<int> GetUnreadConversationsCountAsync(string userId, bool isDoctor)
//        {
//            try
//            {
//                var query = _dbSet
//                    .Include(c => c.Messages)
//                    .Where(c => !c.IsDeleted);

//                if (isDoctor)
//                {
//                    query = query.Where(c => c.DoctorId == userId);
//                }
//                else
//                {
//                    query = query.Where(c => c.PatientId == userId);
//                }

//                return await query
//                    .CountAsync(c => c.Messages.Any(m =>
//                        !m.IsRead &&
//                        m.SenderId != userId));
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting unread conversations count for user {UserId}", userId);
//                throw;
//            }
//        }

//        public async Task MarkConversationAsDeletedAsync(string conversationId)
//        {
//            try
//            {
//                var conversation = await _dbSet.FindAsync(conversationId);
//                if (conversation != null)
//                {
//                    conversation.IsDeleted = true;
//                    conversation.DeletedAt = DateTime.UtcNow;
//                    conversation.IsActive = false;

//                    await _context.SaveChangesAsync();
//                    _logger.LogInformation("Marked conversation {ConversationId} as deleted", conversationId);
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error marking conversation {ConversationId} as deleted", conversationId);
//                throw;
//            }
//        }

//        public async Task UpdateLastMessageTimeAsync(string conversationId, DateTime timestamp)
//        {
//            try
//            {
//                var conversation = await _dbSet.FindAsync(conversationId);
//                if (conversation != null)
//                {
//                    conversation.LastMessageAt = timestamp;
//                    await _context.SaveChangesAsync();
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error updating last message time for conversation {ConversationId}",
//                    conversationId);
//                throw;
//            }
//        }

//        public override async Task<Conversation> UpdateAsync(Conversation entity)
//        {
//            await base.UpdateAsync(entity);
//            return entity;
//        }
//        public override async Task<bool> DeleteAsync(string id)
//        {
//            await base.DeleteAsync(id);
//            return true;
//        }
//        public override async Task<Conversation> AddAsync(Conversation entity)
//        {
//            await base.AddAsync(entity);
//            return entity;
//        }

//    }
//}

using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DoctorAppointment.Infrastructure.Repository
{
    public class ConversationRepository : GenericRepository<Conversation>, IConversationRepository
    {
        public ConversationRepository(
            HealthcareDbContext context,
            ILogger<ConversationRepository> logger)
            : base(context, logger)
        {
        }

        #region Interface Implementation - Basic CRUD (Override from GenericRepository)

        public override async Task<Conversation> AddAsync(Conversation entity)
        {
            await base.AddAsync(entity);
            return entity;
        }

        public override async Task<Conversation> UpdateAsync(Conversation entity)
        {
            await base.UpdateAsync(entity);
            return entity;
        }

        public override async Task<bool> DeleteAsync(string id)
        {
            await base.DeleteAsync(id);
            return true;
        }

        #endregion

        #region Interface Implementation - Conversation Specific Methods

        /// <summary>
        /// Gets conversation by ID with all messages (paginated)
        /// Interface: GetByIdWithMessagesAsync
        /// </summary>
        public async Task<Conversation> GetByIdWithMessagesAsync(string id)
        {
            try
            {
                var conversation = await _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(50))
                    .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

                if (conversation == null)
                {
                    _logger.LogWarning("Conversation {ConversationId} not found", id);
                }

                return conversation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversation {ConversationId} with messages", id);
                throw;
            }
        }

        /// <summary>
        /// Gets conversation by patient and doctor IDs
        /// Interface: GetByParticipantsAsync
        /// Original method name: GetConversationByParticipantsAsync
        /// </summary>
        public async Task<Conversation> GetByParticipantsAsync(string patientId, string doctorId)
        {
            try
            {
                return await _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .Where(c => !c.IsDeleted)
                    .FirstOrDefaultAsync(c => c.PatientId == patientId && c.DoctorId == doctorId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversation between Patient {PatientId} and Doctor {DoctorId}",
                    patientId, doctorId);
                throw;
            }
        }

        /// <summary>
        /// Gets all conversations for a specific patient
        /// Interface: GetByPatientIdAsync
        /// </summary>
        public async Task<IEnumerable<Conversation>> GetByPatientIdAsync(string patientId)
        {
            try
            {
                return await _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .Where(c => !c.IsDeleted && c.PatientId == patientId)
                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversations for patient {PatientId}", patientId);
                throw;
            }
        }

        /// <summary>
        /// Gets all conversations for a specific doctor
        /// Interface: GetByDoctorIdAsync
        /// </summary>
        public async Task<IEnumerable<Conversation>> GetByDoctorIdAsync(string doctorId)
        {
            try
            {
                return await _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .Where(c => !c.IsDeleted && c.DoctorId == doctorId)
                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversations for doctor {DoctorId}", doctorId);
                throw;
            }
        }

        /// <summary>
        /// Gets all active (non-deleted) conversations
        /// Interface: GetActiveConversationsAsync
        /// </summary>
        /// 

        

          public async Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userid)
                {
                    try
                    {
                        return await _dbSet
                            .Include(c => c.Patient)
                                .ThenInclude(p => p.User)
                            .Include(c => c.Doctor)
                                .ThenInclude(d => d.User)
                            .Where(c => !c.IsDeleted && (c.DoctorId== userid || c.PatientId== userid))
                            .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
                            .ToListAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error getting active conversations");
                        throw;
                    }
                }
        public async Task<IEnumerable<Conversation>> GetActiveConversationsAsync()
        {
            try
            {
                return await _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .Where(c => !c.IsDeleted && c.IsActive)
                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active conversations");
                throw;
            }
        }

        /// <summary>
        /// Gets conversations with unread messages for a specific user
        /// Interface: GetConversationsWithUnreadMessagesAsync
        /// </summary>
        public async Task<IEnumerable<Conversation>> GetConversationsWithUnreadMessagesAsync(string userId)
        {
            try
            {
                return await _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .Include(c => c.Messages)
                    .Where(c => !c.IsDeleted &&
                               (c.PatientId == userId || c.DoctorId == userId) &&
                               c.Messages.Any(m => !m.IsRead && m.SenderId != userId))
                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversations with unread messages for user {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Gets count of unread messages in a specific conversation for a user
        /// Interface: GetUnreadMessageCountAsync
        /// </summary>
        public async Task<int> GetUnreadMessageCountAsync(string conversationId, string userId)
        {
            try
            {
                var conversation = await _dbSet
                    .Include(c => c.Messages)
                    .FirstOrDefaultAsync(c => c.Id == conversationId && !c.IsDeleted);

                if (conversation == null)
                    return 0;

                return conversation.Messages
                    .Count(m => !m.IsRead && m.SenderId != userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread message count for conversation {ConversationId} and user {UserId}",
                    conversationId, userId);
                throw;
            }
        }

        /// <summary>
        /// Marks a conversation as deleted (soft delete)
        /// Interface: MarkConversationAsDeletedAsync - Returns Task<bool>
        /// Original method returned Task (void)
        /// </summary>
        public async Task<bool> MarkConversationAsDeletedAsync(string id)
        {
            try
            {
                var conversation = await _dbSet.FindAsync(id);
                if (conversation == null)
                {
                    _logger.LogWarning("Conversation {ConversationId} not found for deletion", id);
                    return false;
                }

                conversation.IsDeleted = true;
                conversation.DeletedAt = DateTime.UtcNow;
                conversation.IsActive = false;

                await _context.SaveChangesAsync();
                _logger.LogInformation("Marked conversation {ConversationId} as deleted", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking conversation {ConversationId} as deleted", id);
                throw;
            }
        }

        /// <summary>
        /// Restores a soft-deleted conversation
        /// Interface: RestoreConversationAsync
        /// </summary>
        public async Task<bool> RestoreConversationAsync(string id)
        {
            try
            {
                var conversation = await _dbSet
                    .IgnoreQueryFilters() // To get deleted conversations
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (conversation == null)
                {
                    _logger.LogWarning("Conversation {ConversationId} not found for restoration", id);
                    return false;
                }

                conversation.IsDeleted = false;
                conversation.DeletedAt = null;
                conversation.IsActive = true;

                await _context.SaveChangesAsync();
                _logger.LogInformation("Restored conversation {ConversationId}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring conversation {ConversationId}", id);
                throw;
            }
        }

        #endregion

        #region Additional Helper Methods (Keep existing functionality)

        /// <summary>
        /// Gets all conversations for a user (patient or doctor)
        /// This is a helper method, not from interface
        /// </summary>
        public async Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId, bool isDoctor)
        {
            try
            {
                var query = _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .Where(c => !c.IsDeleted);

                if (isDoctor)
                {
                    query = query.Where(c => c.DoctorId == userId);
                }
                else
                {
                    query = query.Where(c => c.PatientId == userId);
                }

                return await query
                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversations for user {UserId}, IsDoctor: {IsDoctor}",
                    userId, isDoctor);
                throw;
            }
        }

        /// <summary>
        /// Gets conversation with paginated messages
        /// This is a helper method, not from interface
        /// </summary>
        public async Task<Conversation?> GetConversationWithMessagesAsync(
            string conversationId,
            int pageNumber = 1,
            int pageSize = 50)
        {
            try
            {
                var conversation = await _dbSet
                    .Include(c => c.Patient)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Doctor)
                        .ThenInclude(d => d.User)
                    .FirstOrDefaultAsync(c => c.Id == conversationId && !c.IsDeleted);

                if (conversation != null)
                {
                    // Load paginated messages separately
                    await _context.Entry(conversation)
                        .Collection(c => c.Messages)
                        .Query()
                        .OrderByDescending(m => m.CreatedAt)
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .LoadAsync();
                }

                return conversation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversation {ConversationId} with messages", conversationId);
                throw;
            }
        }

        /// <summary>
        /// Checks if a user is a participant in a conversation
        /// This is a helper method, not from interface
        /// </summary>
        public async Task<bool> IsUserInConversationAsync(string conversationId, string userId)
        {
            try
            {
                return await _dbSet
                    .Where(c => !c.IsDeleted)
                    .AnyAsync(c => c.Id == conversationId &&
                                  (c.PatientId == userId || c.DoctorId == userId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user {UserId} is in conversation {ConversationId}",
                    userId, conversationId);
                throw;
            }
        }

        /// <summary>
        /// Gets count of conversations with unread messages for a user
        /// This is a helper method, not from interface
        /// </summary>
        public async Task<int> GetUnreadConversationsCountAsync(string userId, bool isDoctor)
        {
            try
            {
                var query = _dbSet
                    .Include(c => c.Messages)
                    .Where(c => !c.IsDeleted);

                if (isDoctor)
                {
                    query = query.Where(c => c.DoctorId == userId);
                }
                else
                {
                    query = query.Where(c => c.PatientId == userId);
                }

                return await query
                    .CountAsync(c => c.Messages.Any(m =>
                        !m.IsRead &&
                        m.SenderId != userId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread conversations count for user {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Updates the last message timestamp for a conversation
        /// This is a helper method, not from interface
        /// </summary>
        public async Task UpdateLastMessageTimeAsync(string conversationId, DateTime timestamp)
        {
            try
            {
                var conversation = await _dbSet.FindAsync(conversationId);
                if (conversation != null)
                {
                    conversation.LastMessageAt = timestamp;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating last message time for conversation {ConversationId}",
                    conversationId);
                throw;
            }
        }

        #endregion
    }
}