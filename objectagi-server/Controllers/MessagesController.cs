using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.BusinessLogic;
using FrontEndObjectAGI.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/conversations/{chatId}/messages")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly ApplicationDbContext_Messages _contextMessages;
        private readonly ApplicationDbContext_Contacts _contextContacts;
        private readonly ILogger<MessagesController> _logger;

        public MessagesController(
            ApplicationDbContext_Messages contextMessages,
            ApplicationDbContext_Contacts contextContacts,
            ILogger<MessagesController> logger)
        {
            _contextMessages = contextMessages;
            _contextContacts = contextContacts;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(Guid chatId, [FromQuery] int limit = 50)
        {
            try
            {
                _logger.LogInformation($"Fetching messages for chat ID {chatId} with limit {limit}.");

                var messages = await _contextMessages.MessengerMessages
                    .Where(m => m.ChatId == chatId)
                    .OrderByDescending(m => m.CreatedAt)
                    .Take(limit)
                    .Select(m => new
                    {
                        m.Id,
                        m.ChatId,
                        m.ContactId,
                        m.Value,
                        m.CreatedAt
                    })
                    .ToListAsync();

                if (!messages.Any())
                {
                    _logger.LogWarning($"No messages found for chat ID {chatId}.");
                    return NotFound(new { error = "No messages found for the specified chatId" });
                }

                var contactIds = messages.Select(m => m.ContactId.ToString()).Distinct().ToList();
                var contacts = await _contextContacts.MessengerContacts
                    .Where(mc => contactIds.Contains(mc.Id))
                    .Select(mc => new { mc.Id, mc.Name, mc.Avatar })
                    .ToListAsync();

                var result = messages.Select(m => new
                {
                    m.Id,
                    m.ChatId,
                    m.ContactId,
                    m.Value,
                    m.CreatedAt,
                    Sender = contacts.FirstOrDefault(c => c.Id == m.ContactId.ToString())
                }).ToList();

                _logger.LogInformation($"Retrieved {messages.Count} messages for chat ID {chatId}.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching messages for chat {ChatId}: {Message}", chatId, ex.Message);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> PostMessage(Guid chatId, [FromBody] CreateMessageDto message)
        {
            try
            {
                if (!ModelState.IsValid || string.IsNullOrEmpty(message.ContactId) || string.IsNullOrEmpty(message.Value))
                {
                    _logger.LogWarning($"Invalid message data for chat ID {chatId}.");
                    return BadRequest(new { error = "Invalid message data" });
                }

                if (!Guid.TryParse(message.ContactId, out var contactId))
                {
                    _logger.LogWarning($"Invalid ContactId format for chat ID {chatId}.");
                    return BadRequest(new { error = "Invalid ContactId format" });
                }

                var contactExists = await _contextContacts.MessengerContacts.AnyAsync(mc => mc.Id == message.ContactId);
                if (!contactExists)
                {
                    _logger.LogWarning($"Contact ID {message.ContactId} not found for chat ID {chatId}.");
                    return NotFound(new { error = "Contact not found" });
                }

                var newMessage = new MessengerMessage
                {
                    Id = Guid.NewGuid(),
                    ChatId = chatId,
                    ContactId = contactId,
                    Value = message.Value,
                    CreatedAt = DateTime.UtcNow
                };

                _contextMessages.MessengerMessages.Add(newMessage);
                await _contextMessages.SaveChangesAsync();

                // Populate context for the pipeline (this is what DER will read)
                EnvironmentPipeline.ActiveChatId = chatId;
                EnvironmentPipeline.ActiveEHumanContactId = contactId;

                _logger.LogInformation($"Posted message for chat ID {chatId}.");
                return Ok(new
                {
                    newMessage.Id,
                    newMessage.ChatId,
                    newMessage.ContactId,
                    newMessage.Value,
                    newMessage.CreatedAt,
                    Sender = await _contextContacts.MessengerContacts
                        .Where(mc => mc.Id == message.ContactId)
                        .Select(mc => new { mc.Id, mc.Name, mc.Avatar })
                        .FirstOrDefaultAsync()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting message for chat {ChatId}: {Message}", chatId, ex.Message);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}