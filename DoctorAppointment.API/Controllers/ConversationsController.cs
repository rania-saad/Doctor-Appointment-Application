

using DoctorAppointment.Application.DTOs.Chatting;
using DoctorAppointment.Application.DTOs.Chatting.Conversation;
using DoctorAppointment.Application.DTOs.Chatting.ConversationDTO;
using DoctorAppointment.Application.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
    //[Authorize]

    [ApiController]
    [Route("api/[controller]")]
    public class ConversationController : ControllerBase
    {
        private readonly IConversationService _conversationService;
        private readonly ILogger<ConversationController> _logger;

        public ConversationController(
            IConversationService conversationService,
            ILogger<ConversationController> logger)
        {
            _conversationService = conversationService;
            _logger = logger;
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

        // string CurrentUserId = "12";


        [HttpPost]
        [ProducesResponseType(typeof(ConversationDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ConversationDto>> CreateConversation(
            [FromBody] CreateConversationDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var currentUserId = CurrentUserId; // Dummy userId
                var conversation = await _conversationService.CreateConversationAsync(dto, currentUserId);

                return Ok(conversation);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating conversation");
                return StatusCode(500, new { message = "An error occurred while creating the conversation" });
            }
        }

        [HttpGet("my-conversations")]
        [ProducesResponseType(typeof(IEnumerable<ConversationDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ConversationDto>>> GetMyConversations()
        {
            try
            {
                var currentUserId = CurrentUserId; // Dummy userId
                var isDoctor = false; // Dummy role

                var conversations = await _conversationService
                    .GetUserConversationsAsync(currentUserId);

                return Ok(conversations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user conversations");
                return StatusCode(500, new { message = "An error occurred while retrieving conversations" });
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ConversationDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ConversationDetailDto>> GetConversationDetails(
            string id,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                if (id == "")
                    return BadRequest(new { message = "Invalid conversation ID" });

                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 50;

                var currentUserId = CurrentUserId; // Dummy userId
                var conversation = await _conversationService
                    .GetConversationDetailsAsync(id, currentUserId, pageNumber, pageSize);

                if (conversation == null)
                    return NotFound(new { message = "Conversation not found" });

                return Ok(conversation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversation details for ID {ConversationId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving conversation details" });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteConversation(string id)
        {
            try
            {
                if (id == "")
                    return BadRequest(new { message = "Invalid conversation ID" });

                var currentUserId = CurrentUserId; // Dummy userId
                var result = await _conversationService.DeleteConversationAsync(id, currentUserId);

                if (!result)
                    return NotFound(new { message = "Conversation not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting conversation {ConversationId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the conversation" });
            }
        }

        [HttpGet("unread-count")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> GetUnreadConversationsCount()
        {
            try
            {
                var currentUserId = CurrentUserId; // Dummy userId
                var isDoctor = false; // Dummy role

                var count = await _conversationService
                    .GetUnreadConversationsCountAsync(currentUserId, isDoctor);

                return Ok(new { unreadCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread conversations count");
                return StatusCode(500, new { message = "An error occurred while retrieving unread count" });
            }
        }
    }
}
