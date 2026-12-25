using Microsoft.AspNetCore.Mvc;
using M_Models.M_Dtos;
using M_Repositories;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Linq;
using System.Collections.Generic;

namespace M_Controllers
{
    [Route("api/M_messenger/messages")]
    [ApiController]
    public class M_MessagesController : ControllerBase
    {
        private readonly M_IMessengerRepository M_repository;
        private readonly ILogger<M_MessagesController> _logger;

        public M_MessagesController(M_IMessengerRepository M_repository, ILogger<M_MessagesController> logger)
        {
            this.M_repository = M_repository;
            this._logger = logger;
        }

        private string ResolveContactId()
        {
            // 1. Try real authenticated user token
            var authenticatedUserId = User?.Claims?.FirstOrDefault(c => c.Type == "sub")?.Value
                                   ?? User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(authenticatedUserId))
            {
                return authenticatedUserId;
            }

            // 2. Fall back to X-Guest-Id header for isolated guest session
            if (Request.Headers.TryGetValue("X-Guest-Id", out var guestHeader) && !string.IsNullOrEmpty(guestHeader))
            {
                return $"guest_{guestHeader}";
            }

            return string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<List<M_MessageDto>>> M_GetMessages([FromQuery(Name = "M_chatId")] string M_chatId)
        {
            if (string.IsNullOrEmpty(M_chatId))
            {
                _logger.LogWarning("M_GetMessages: M_chatId is empty");
                return BadRequest(new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "One or more validation errors occurred.",
                    status = 400,
                    errors = new { M_chatId = new[] { "The M_chatId field is required." } }
                });
            }

            try
            {
                var M_messages = await M_repository.M_GetMessagesAsync(M_chatId);
                _logger.LogInformation("M_GetMessages [ChatId: {ChatId}] returned {Count} messages: {Messages}",
                    M_chatId, M_messages.Count, System.Text.Json.JsonSerializer.Serialize(
                        M_messages.Select(m => new
                        {
                            m.M_Id,
                            m.M_Value,
                            CreatedAt = string.IsNullOrEmpty(m.M_CreatedAt) ? "MISSING" : m.M_CreatedAt
                        })));
                return Ok(M_messages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "M_GetMessages [ChatId: {ChatId}] failed", M_chatId);
                return StatusCode(500, new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    title = "An error occurred while processing the request.",
                    status = 500,
                    errors = new { Message = ex.Message }
                });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> M_DeleteChat([FromQuery(Name = "M_chatId")] string M_chatId)
        {
            if (string.IsNullOrEmpty(M_chatId))
            {
                _logger.LogWarning("M_DeleteChat: M_chatId is empty");
                return BadRequest(new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "One or more validation errors occurred.",
                    status = 400,
                    errors = new { M_chatId = new[] { "The M_chatId field is required." } }
                });
            }

            try
            {
                await M_repository.M_DeleteChatAsync(M_chatId);
                _logger.LogInformation("M_DeleteChat [ChatId: {ChatId}] succeeded", M_chatId);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "M_DeleteChat [ChatId: {ChatId}] failed", M_chatId);
                return StatusCode(500, new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    title = "An error occurred while processing the request.",
                    status = 500,
                    errors = new { Message = ex.Message }
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<List<M_MessageDto>>> M_SendMessage([FromBody] M_SendMessageRequest M_request)
        {
            if (M_request == null || string.IsNullOrEmpty(M_request.M_ChatId) || string.IsNullOrEmpty(M_request.M_Message))
            {
                _logger.LogWarning("M_SendMessage: Invalid request payload parameters: {Request}",
                    System.Text.Json.JsonSerializer.Serialize(M_request));
                return BadRequest(new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "One or more validation errors occurred.",
                    status = 400,
                    errors = new
                    {
                        M_ChatId = string.IsNullOrEmpty(M_request?.M_ChatId) ? new[] { "The M_ChatId field is required." } : null,
                        M_Message = string.IsNullOrEmpty(M_request?.M_Message) ? new[] { "The M_Message field is required." } : null
                    }
                });
            }

            try
            {
                // Resolve identity dynamically (JWT token or X-Guest-Id header)
                string boundContactId = ResolveContactId();
                if (string.IsNullOrEmpty(boundContactId))
                {
                    return Unauthorized(new { message = "Identity or Guest ID could not be established." });
                }

                var M_messages = await M_repository.M_SendMessageAsync(M_request.M_ChatId, boundContactId, M_request.M_Message);

                _logger.LogInformation("M_SendMessage [ChatId: {ChatId}] returned {Count} messages: {Messages}",
                    M_request.M_ChatId, M_messages.Count, System.Text.Json.JsonSerializer.Serialize(
                        M_messages.Select(m => new
                        {
                            m.M_Id,
                            m.M_Value,
                            CreatedAt = string.IsNullOrEmpty(m.M_CreatedAt) ? "MISSING" : m.M_CreatedAt
                        })));
                return Ok(M_messages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "M_SendMessage [ChatId: {ChatId}] failed", M_request.M_ChatId);
                return StatusCode(500, new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    title = "An error occurred while processing the request.",
                    status = 500,
                    errors = new { Message = ex.Message }
                });
            }
        }
    }

    public class M_SendMessageRequest
    {
        [System.Text.Json.Serialization.JsonPropertyName("m_ChatId")]
        public string M_ChatId { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("m_ContactId")]
        public string? M_ContactId { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("m_Message")]
        public string M_Message { get; set; } = string.Empty;
    }
}