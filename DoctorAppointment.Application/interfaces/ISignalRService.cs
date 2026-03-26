using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.interfaces
{
    public interface ISignalRService
    {
        Task SendMessageToUser(string userId, string method, object data);
        Task SendMessageToConversation(string conversationId, string method, object data);
    }

}
