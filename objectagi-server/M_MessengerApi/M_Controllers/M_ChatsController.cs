using M_Models.M_Dtos;
using M_Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace M_Controllers
{
    [Route("api/M_messenger/chat-list")]
    [ApiController]
    public class M_ChatsController : ControllerBase
    {
        private readonly M_IMessengerRepository M_repository;

        public M_ChatsController(M_IMessengerRepository M_repository)
        {
            this.M_repository = M_repository;
        }

        private string ResolveUserId()
        {
            // 1. Try real logged-in user from token claims
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? User?.FindFirst("sub")?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                return userId;
            }

            // 2. Fall back to X-Guest-Id header for complete session isolation
            if (Request.Headers.TryGetValue("X-Guest-Id", out var guestHeader) && !string.IsNullOrEmpty(guestHeader))
            {
                return $"guest_{guestHeader}";
            }

            return string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<List<M_ChatDto>>> M_GetChats()
        {
            var userId = ResolveUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User identity or Guest ID could not be verified.");
            }

            var M_chats = await M_repository.M_GetChatsAsync(userId);
            return Ok(M_chats);
        }

        [HttpPost]
        public async Task<ActionResult<M_ChatDto>> M_CreateChat(M_ChatDto M_chatDto)
        {
            var userId = ResolveUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User identity or Guest ID could not be verified.");
            }

            var M_createdChat = await M_repository.M_CreateChatAsync(M_chatDto, userId);
            return CreatedAtAction(nameof(M_GetChats), new { M_id = M_createdChat.M_Id }, M_createdChat);
        }
    }
}