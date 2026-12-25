using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/conversations/{chatId}/participants")]
    [ApiController]
    public class ParticipantsController : ControllerBase
    {
        private readonly ApplicationDbContext_ChatContacts _contextChatContacts;
        private readonly ApplicationDbContext_Contacts _contextContacts;
        private readonly ILogger<ParticipantsController> _logger;

        public ParticipantsController(
            ApplicationDbContext_ChatContacts contextChatContacts,
            ApplicationDbContext_Contacts contextContacts,
            ILogger<ParticipantsController> logger)
        {
            _contextChatContacts = contextChatContacts;
            _contextContacts = contextContacts;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetParticipants(Guid chatId)
        {
            try
            {
                _logger.LogInformation($"Fetching participants for chat ID {chatId}.");

                // Fetch chat_contacts first
                var chatContacts = await _contextChatContacts.ChatContacts
                    .Where(cc => cc.ChatId == chatId)
                    .Select(cc => new { cc.ContactId })
                    .ToListAsync();

                if (!chatContacts.Any())
                {
                    _logger.LogWarning($"No participants found for chat ID {chatId}.");
                    return NotFound(new { error = "No participants found for the specified chatId" });
                }

                // Fetch contact details separately
                var contactIds = chatContacts.Select(cc => cc.ContactId.ToString()).Distinct().ToList();
                var contacts = await _contextContacts.MessengerContacts
                    .Where(mc => contactIds.Contains(mc.Id))
                    .Select(mc => new { mc.Id, mc.Name, mc.Avatar })
                    .ToListAsync();

                // Combine results
                var participants = chatContacts.Select(cc => new
                {
                    cc.ContactId,
                    Contact = contacts.FirstOrDefault(mc => mc.Id == cc.ContactId.ToString())
                }).ToList();

                _logger.LogInformation($"Retrieved {participants.Count} participants for chat ID {chatId}.");
                return Ok(participants);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching participants for chat {ChatId}: {Message}", chatId, ex.Message);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}