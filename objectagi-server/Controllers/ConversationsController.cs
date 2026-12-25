using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/conversations")]
    [ApiController]
    public class ConversationsController : ControllerBase
    {
        private readonly ApplicationDbContext_Conversations _contextConversations;
        private readonly ApplicationDbContext_ChatContacts _contextChatContacts;
        private readonly ILogger<ConversationsController> _logger;

        public ConversationsController(
            ApplicationDbContext_Conversations contextConversations,
            ApplicationDbContext_ChatContacts contextChatContacts,
            ILogger<ConversationsController> logger)
        {
            _contextConversations = contextConversations;
            _contextChatContacts = contextChatContacts;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetConversations()
        {
            try
            {
                _logger.LogInformation("Fetching all conversations.");
                var conversations = await _contextConversations.Chats.ToListAsync();
                _logger.LogInformation($"Retrieved {conversations.Count} conversations.");
                return Ok(conversations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching conversations: {Message}", ex.Message);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{chatId}")]
        public async Task<IActionResult> UpdateConversation(Guid chatId, [FromBody] UpdateConversationDto conversation)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning($"Invalid conversation data for chat ID {chatId}.");
                    return BadRequest(new { error = "Invalid conversation data" });
                }

                var existing = await _contextConversations.Chats.FindAsync(chatId);
                if (existing == null)
                {
                    _logger.LogWarning($"Conversation with ID {chatId} not found.");
                    return NotFound(new { error = "Conversation not found" });
                }

                existing.UnreadCount = conversation.UnreadCount;
                existing.Muted = conversation.Muted;
                existing.LastMessage = conversation.LastMessage;
                existing.LastMessageAt = conversation.LastMessageAt;

                await _contextConversations.SaveChangesAsync();
                _logger.LogInformation($"Updated conversation with ID {chatId}.");
                return Ok(new { message = "Conversation updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating conversation for chat {ChatId}: {Message}", chatId, ex.Message);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateConversation([FromBody] CreateConversationDto conversation)
        {
            try
            {
                if (!ModelState.IsValid || conversation.ParticipantIds == null || !conversation.ParticipantIds.Any())
                {
                    _logger.LogWarning("Invalid conversation data.");
                    return BadRequest(new { error = "Invalid conversation data or no participants provided" });
                }

                var newChat = new MessengerChat
                {
                    Id = Guid.NewGuid(),
                    UnreadCount = 0,
                    Muted = false
                };

                _contextConversations.Chats.Add(newChat);

                foreach (var participantId in conversation.ParticipantIds)
                {
                    if (!Guid.TryParse(participantId, out var contactId))
                    {
                        _logger.LogWarning($"Invalid participant ID format: {participantId}.");
                        return BadRequest(new { error = $"Invalid participant ID format: {participantId}" });
                    }

                    _contextChatContacts.ChatContacts.Add(new ChatContact
                    {
                        ChatId = newChat.Id,
                        ContactId = contactId
                    });
                }

                await _contextConversations.SaveChangesAsync();
                await _contextChatContacts.SaveChangesAsync();

                _logger.LogInformation($"Created conversation with ID {newChat.Id}.");
                return Ok(new { newChat.Id, message = "Conversation created successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating conversation: {Message}", ex.Message);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}