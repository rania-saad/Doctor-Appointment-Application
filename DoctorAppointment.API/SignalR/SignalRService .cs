using DoctorAppointment.Application.interfaces;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.API.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace DoctorAppointment.API.signalR
{
    public class SignalRService : ISignalRService
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public SignalRService(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendMessageToUser(string userId, string method, object data)
        {
            await _hubContext.Clients
                .Group($"user_{userId}")
                .SendAsync(method, data);
        }

        public async Task SendMessageToConversation(string conversationId, string method, object data)
        {
            await _hubContext.Clients
                .Group($"conversation_{conversationId}")
                .SendAsync(method, data);
        }
    }

}
