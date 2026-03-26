using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoctorAppointment.Domain.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DoctorAppointment.Domain.IRepository
{
    public interface IConversationRepository :IGenericRepository<Conversation>
    {
        // Basic CRUD
        //Task<Conversation> GetByIdAsync(string id);
        Task<Conversation> GetByIdWithMessagesAsync(string conversationId);
        //Task<IEnumerable<Conversation>> GetAllAsync();
        //Task<Conversation> CreateAsync(Conversation conversation);
        Task<Conversation> UpdateAsync(Conversation conversation);
        //Task<bool> DeleteAsync(string id);
        //Task<bool> ExistsAsync(string id);

        // Conversation-specific queries
        Task<Conversation> GetByParticipantsAsync(string patientId, string doctorId);
        Task<IEnumerable<Conversation>> GetByPatientIdAsync(string patientId);
        Task<IEnumerable<Conversation>> GetByDoctorIdAsync(string doctorId);
        Task<IEnumerable<Conversation>> GetActiveConversationsAsync();
        Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userid);

        Task<IEnumerable<Conversation>> GetConversationsWithUnreadMessagesAsync(string userId);
        //Task<int> GetUnreadMessageCountAsync(string conversationId, string userId);
        Task<int> GetUnreadConversationsCountAsync(string userId, bool isDoctor);
        Task<bool> MarkConversationAsDeletedAsync(string id);
        Task<bool> RestoreConversationAsync(string id);
        //Task<int> GetUnreadConversationsCountAsync(string userId, bool isDoctor);
        Task<bool> IsUserInConversationAsync(string conversationId, string userId);
    }
}
