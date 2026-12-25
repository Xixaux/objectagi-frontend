using M_Models.M_Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace M_Repositories
{
    public interface M_IMessengerRepository
    {
        Task<List<M_ContactDto>> M_GetContactsAsync(bool isGuest = false, string? userId = null);
        Task<M_ContactDto?> M_GetContactAsync(string M_id);
        Task M_UpdateContactAsync(M_ContactDto M_contactDto);
        Task M_DeleteContactAsync(string M_id);
        Task<List<M_ChatDto>> M_GetChatsAsync(string userId);
        Task<M_ChatDto> M_CreateChatAsync(M_ChatDto M_chatDto, string userId);
        Task<List<M_MessageDto>> M_GetMessagesAsync(string M_chatId);
        Task M_DeleteChatAsync(string M_chatId);
        Task<List<M_MessageDto>> M_SendMessageAsync(string M_chatId, string M_contactId, string M_message);
        Task<M_ProfileDto?> M_GetProfileAsync(string M_id);
        Task M_UpdateProfileAsync(M_ProfileDto M_profileDto);
        Task CreateContactAsync(M_ContactDto M_contactDto, string? userId);
    }
}