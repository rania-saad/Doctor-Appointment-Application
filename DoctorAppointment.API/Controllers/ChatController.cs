using DoctorAppointment.API.Hubs;
using DoctorAppointment.Application.DTOs.Chatting.MessageDTO;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
        //[Authorize]
        [ApiController]
        [Route("api/[controller]")]
        public class ChatController : ControllerBase
        {
            private readonly IMessageService _messageService;
            private readonly IConversationService _conversationService;
            private readonly IHubContext<ChatHub> _hubContext;

        public ChatController(
             IMessageService messageService,
             IConversationService conversationService,
             IHubContext<ChatHub> hubContext)
                {
            _messageService = messageService;
            _conversationService = conversationService;
            _hubContext = hubContext;
        }

        private string CurrentUserId
        {
            get
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    throw new UnauthorizedAccessException("User is not authenticated");

                return userId; // ارجعها مباشرة كسلسلة
            }
        }


        [HttpGet("conversations")]
            public async  Task<IActionResult> GetConversations()
            {
                var userId = CurrentUserId;
                var isDoctor = User.IsInRole("Doctor");

                var conversations = await _conversationService.GetUserConversationsAsync(userId);
                return Ok(conversations);
            }

            [HttpGet("conversations/{conversationId}/messages")]
            public async Task<IActionResult> GetMessages(
                string conversationId,
                [FromQuery] int pageNumber = 1,
                [FromQuery] int pageSize = 50)
            {
            var userId = CurrentUserId;

                var messages = await _messageService.GetConversationMessagesAsync(
                    conversationId, userId, pageNumber, pageSize);

                return Ok(messages);
            }

        [HttpPost("messages")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            var userId = CurrentUserId;

            var message = await _messageService.SendMessageAsync(dto, userId);

            await _hubContext.Clients.Group(dto.ConversationId.ToString())
                .SendAsync("ReceiveMessage", message);

            return Ok(new { message = "Message sent successfully" });
        }

    }
}

