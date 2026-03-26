using DoctorAppointment.Application.DTOs.Chatting.MessageDTO;
using DoctorAppointment.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Route("api/messages")]
    [Authorize]

    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly ILogger _logger;


        public MessagesController(IMessageService messageService, ILogger<ConversationController> logger)
        {
            _logger = logger;
            _messageService = messageService;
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



        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {

            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var currentUserId = CurrentUserId; // Dummy userId
                await _messageService.SendMessageAsync(dto, currentUserId);

                return Ok();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Message");
                return StatusCode(500, new { message = "An error occurred while creating the Message" });

            }
        }

        [HttpGet("conversation/{conversationId}")]
        public async Task<IActionResult> GetConversationMessages(
            string conversationId,
            int pageNumber = 1,
            int pageSize = 50)
        {
            var messages = await _messageService.GetConversationMessagesAsync(
                conversationId,
                CurrentUserId,
                pageNumber,
                pageSize);

            return Ok(messages);
        }

        //[HttpPost("read")]
        //public async Task<IActionResult> MarkAsRead([FromBody] List<string> messageIds)
        //{
        //    await _messageService.MarkMessagesAsReadAsync(messageIds, CurrentUserId);
        //    return Ok();
        //}

        [HttpPost("{messageId}/seen")]
        public async Task<IActionResult> MarkAsSeen(string messageId)
        {
            try
            {
                var userId = CurrentUserId;
                await _messageService.MarkMessageAsSeenAsync(messageId, userId);
                return Ok();
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, "Not allowed to mark this message");
            }
        }


        [HttpDelete("{messageId}")]
        public async Task<IActionResult> Delete(string messageId)
        {
            await _messageService.DeleteMessageAsync(messageId, CurrentUserId);
            return Ok();
        }

        [HttpGet("unread-count/{conversationId}")]
        public async Task<IActionResult> GetUnreadCount(string conversationId)
        {
            var count = await _messageService
                .GetUnreadMessageCountAsync(conversationId, CurrentUserId);

            return Ok(count);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            string conversationId,
            string term)
        {
            var result = await _messageService
                .SearchMessagesAsync(conversationId, term, CurrentUserId);

            return Ok(result);
        }

        [HttpPost("{messageId}/favorite")]
        public async Task<IActionResult> ToggleFavorite(string messageId)
        {
            await _messageService.ToggleFavoriteAsync(messageId, CurrentUserId);
            return Ok();
        }
    }
}
