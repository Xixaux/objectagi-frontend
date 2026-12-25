using M_Data;
using M_Models;
using M_Models.M_Dtos;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.BusinessLogic;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace M_Repositories
{
    public class M_MessengerRepository : M_IMessengerRepository
    {
        private readonly M_MessengerDbContext M_context;
        private readonly ILogger<M_MessengerRepository> _logger;

        public M_MessengerRepository(M_MessengerDbContext M_context, ILogger<M_MessengerRepository> logger)
        {
            this.M_context = M_context;
            this._logger = logger;
        }

        public async Task<List<M_ContactDto>> M_GetContactsAsync(bool isGuest = false, string? userId = null)
        {
            var query = M_context.M_Contacts
                .Include(M_c => M_c.M_Emails)
                .Include(M_c => M_c.M_PhoneNumbers)
                .Include(M_c => M_c.M_Attachments)
                .AsQueryable();

            if (isGuest)
            {
                // Guest restriction: only retrieve system default AI agents
                query = query.Where(M_c => M_c.M_IsSystem && M_c.M_Name != "Me");
            }
            else
            {
                // Case-insensitive, null-safe check for registered users
                string normalizedUserId = (userId ?? string.Empty).Trim().ToLower();

                query = query.Where(M_c =>
                    (
                        M_c.M_IsSystem ||
                        M_c.M_IsPublic ||
                        (!string.IsNullOrEmpty(normalizedUserId) &&
                         M_c.M_UserId != null &&
                         M_c.M_UserId.ToLower() == normalizedUserId)
                    ) && M_c.M_Name != "Me"
                );
            }

            var M_contacts = await query
                .Select(M_c => new
                {
                    M_Id = M_c.M_Id,
                    M_Avatar = M_c.M_Avatar,
                    M_Name = M_c.M_Name,
                    M_About = M_c.M_About,
                    M_Status = M_c.M_Status,
                    M_Emails = M_c.M_Emails.Select(M_e => new
                    {
                        M_Email = M_e.M_Email,
                        M_Label = M_e.M_Label
                    }).ToList(),
                    M_PhoneNumbers = M_c.M_PhoneNumbers.Select(M_p => new
                    {
                        M_Country = M_p.M_Country,
                        M_PhoneNumber = M_p.M_PhoneNumber,
                        M_Label = M_p.M_Label
                    }).ToList(),
                    M_Title = M_c.M_Title,
                    M_Company = M_c.M_Company,
                    M_Birthday = M_c.M_Birthday,
                    M_Address = M_c.M_Address,
                    M_Attachments = M_c.M_Attachments
                })
                .ToListAsync();

            return M_contacts.Select(M_c => new M_ContactDto
            {
                M_Id = M_c.M_Id,
                M_Avatar = M_c.M_Avatar,
                M_Name = M_c.M_Name,
                M_About = M_c.M_About ?? "",
                M_Status = M_c.M_Status ?? "offline",
                M_Details = new M_ContactDetailsDto
                {
                    M_Emails = M_c.M_Emails.Select(M_e => new M_ContactEmailDto
                    {
                        M_Email = M_e.M_Email,
                        M_Label = M_e.M_Label ?? ""
                    }).ToList(),
                    M_PhoneNumbers = M_c.M_PhoneNumbers.Select(M_p => new M_ContactPhoneNumberDto
                    {
                        M_Country = M_p.M_Country,
                        M_PhoneNumber = M_p.M_PhoneNumber,
                        M_Label = M_p.M_Label ?? ""
                    }).ToList(),
                    M_Title = M_c.M_Title,
                    M_Company = M_c.M_Company ?? "",
                    M_Birthday = M_c.M_Birthday?.ToString("o") ?? "",
                    M_Address = M_c.M_Address ?? ""
                },
                M_Attachments = new M_ContactAttachmentsDto
                {
                    M_Media = M_c.M_Attachments.Where(M_a => M_a.M_Type == "media").Select(M_a => M_a.M_Value).ToList(),
                    M_Docs = M_c.M_Attachments.Where(M_a => M_a.M_Type == "docs").Select(M_a => M_a.M_Value).ToList(),
                    M_Links = M_c.M_Attachments.Where(M_a => M_a.M_Type == "links").Select(M_a => M_a.M_Value).ToList()
                }
            }).ToList();
        }

        public async Task<M_ContactDto?> M_GetContactAsync(string M_id)
        {
            var M_contact = await M_context.M_Contacts
                .Include(M_c => M_c.M_Emails)
                .Include(M_c => M_c.M_PhoneNumbers)
                .Include(M_c => M_c.M_Attachments)
                .Where(M_c => M_c.M_Id == M_id)
                .Select(M_c => new
                {
                    M_Id = M_c.M_Id,
                    M_Avatar = M_c.M_Avatar,
                    M_Name = M_c.M_Name,
                    M_About = M_c.M_About,
                    M_Status = M_c.M_Status,
                    M_Emails = M_c.M_Emails.Select(M_e => new
                    {
                        M_Email = M_e.M_Email,
                        M_Label = M_e.M_Label
                    }).ToList(),
                    M_PhoneNumbers = M_c.M_PhoneNumbers.Select(M_p => new
                    {
                        M_Country = M_p.M_Country,
                        M_PhoneNumber = M_p.M_PhoneNumber,
                        M_Label = M_p.M_Label
                    }).ToList(),
                    M_Title = M_c.M_Title,
                    M_Company = M_c.M_Company,
                    M_Birthday = M_c.M_Birthday,
                    M_Address = M_c.M_Address,
                    M_Attachments = M_c.M_Attachments
                })
                .FirstOrDefaultAsync();

            if (M_contact == null)
                return null;

            return new M_ContactDto
            {
                M_Id = M_contact.M_Id,
                M_Avatar = M_contact.M_Avatar,
                M_Name = M_contact.M_Name,
                M_About = M_contact.M_About ?? "",
                M_Status = M_contact.M_Status ?? "offline",
                M_Details = new M_ContactDetailsDto
                {
                    M_Emails = M_contact.M_Emails.Select(M_e => new M_ContactEmailDto
                    {
                        M_Email = M_e.M_Email,
                        M_Label = M_e.M_Label ?? ""
                    }).ToList(),
                    M_PhoneNumbers = M_contact.M_PhoneNumbers.Select(M_p => new M_ContactPhoneNumberDto
                    {
                        M_Country = M_p.M_Country,
                        M_PhoneNumber = M_p.M_PhoneNumber,
                        M_Label = M_p.M_Label ?? ""
                    }).ToList(),
                    M_Title = M_contact.M_Title,
                    M_Company = M_contact.M_Company ?? "",
                    M_Birthday = M_contact.M_Birthday?.ToString("o") ?? "",
                    M_Address = M_contact.M_Address ?? ""
                },
                M_Attachments = new M_ContactAttachmentsDto
                {
                    M_Media = M_contact.M_Attachments.Where(M_a => M_a.M_Type == "media").Select(M_a => M_a.M_Value).ToList(),
                    M_Docs = M_contact.M_Attachments.Where(M_a => M_a.M_Type == "docs").Select(M_a => M_a.M_Value).ToList(),
                    M_Links = M_contact.M_Attachments.Where(M_a => M_a.M_Type == "links").Select(M_a => M_a.M_Value).ToList()
                }
            };
        }

        public async Task M_UpdateContactAsync(M_ContactDto M_contactDto)
        {
            var M_contact = await M_context.M_Contacts
                .Include(M_c => M_c.M_Emails)
                .Include(M_c => M_c.M_PhoneNumbers)
                .Include(M_c => M_c.M_Attachments)
                .FirstOrDefaultAsync(M_c => M_c.M_Id == M_contactDto.M_Id);

            if (M_contact == null)
                throw new Exception("Contact not found");

            M_contact.M_Avatar = M_contactDto.M_Avatar;
            M_contact.M_Name = M_contactDto.M_Name;
            M_contact.M_About = M_contactDto.M_About;
            M_contact.M_Status = M_contactDto.M_Status;
            M_contact.M_Title = M_contactDto.M_Details.M_Title;
            M_contact.M_Company = M_contactDto.M_Details.M_Company;
            M_contact.M_Birthday = string.IsNullOrEmpty(M_contactDto.M_Details.M_Birthday) ? null : DateTime.Parse(M_contactDto.M_Details.M_Birthday);
            M_contact.M_Address = M_contactDto.M_Details.M_Address;

            M_context.M_ContactEmails.RemoveRange(M_contact.M_Emails);
            M_contact.M_Emails = M_contactDto.M_Details.M_Emails.Select(M_e => new M_ContactEmail
            {
                M_Id = Guid.NewGuid().ToString(),
                M_ContactId = M_contact.M_Id,
                M_Email = M_e.M_Email,
                M_Label = M_e.M_Label
            }).ToList();

            M_context.M_ContactPhoneNumbers.RemoveRange(M_contact.M_PhoneNumbers);
            M_contact.M_PhoneNumbers = M_contactDto.M_Details.M_PhoneNumbers.Select(M_p => new M_ContactPhoneNumber
            {
                M_Id = Guid.NewGuid().ToString(),
                M_ContactId = M_contact.M_Id,
                M_Country = M_p.M_Country,
                M_PhoneNumber = M_p.M_PhoneNumber,
                M_Label = M_p.M_Label
            }).ToList();

            M_context.M_ContactAttachments.RemoveRange(M_contact.M_Attachments);
            M_contact.M_Attachments = M_contactDto.M_Attachments.M_Media.Select(M_m => new M_ContactAttachment
            {
                M_Id = Guid.NewGuid().ToString(),
                M_ContactId = M_contact.M_Id,
                M_Type = "media",
                M_Value = M_m
            }).Concat(M_contactDto.M_Attachments.M_Docs.Select(M_d => new M_ContactAttachment
            {
                M_Id = Guid.NewGuid().ToString(),
                M_ContactId = M_contact.M_Id,
                M_Type = "docs",
                M_Value = M_d
            }).Concat(M_contactDto.M_Attachments.M_Links.Select(M_l => new M_ContactAttachment
            {
                M_Id = Guid.NewGuid().ToString(),
                M_ContactId = M_contact.M_Id,
                M_Type = "links",
                M_Value = M_l
            }))).ToList();

            await M_context.SaveChangesAsync();
        }

        public async Task M_DeleteContactAsync(string M_id)
        {
            var M_contact = await M_context.M_Contacts.FindAsync(M_id);
            if (M_contact != null)
            {
                M_context.M_Contacts.Remove(M_contact);
                await M_context.SaveChangesAsync();
            }
        }

        public async Task<List<M_ChatDto>> M_GetChatsAsync(string userId)
        {
            var M_chats = await M_context.M_Chats
                .Include(M_c => M_c.M_ChatContacts)
                .Where(M_c => M_c.M_ChatContacts.Any(M_cc => M_cc.M_UserId == userId))
                .Select(M_c => new
                {
                    M_Id = M_c.M_Id,
                    M_ContactIds = M_c.M_ChatContacts.Select(M_cc => M_cc.M_ContactId).ToList(),
                    M_UnreadCount = M_c.M_UnreadCount,
                    M_Muted = M_c.M_Muted,
                    M_LastMessage = M_c.M_LastMessage,
                    M_LastMessageAt = M_c.M_LastMessageAt
                })
                .ToListAsync();

            return M_chats.Select(M_c => new M_ChatDto
            {
                M_Id = M_c.M_Id,
                M_ContactIds = M_c.M_ContactIds,
                M_UnreadCount = M_c.M_UnreadCount,
                M_Muted = M_c.M_Muted,
                M_LastMessage = M_c.M_LastMessage ?? "",
                M_LastMessageAt = M_c.M_LastMessageAt?.ToString("o") ?? ""
            }).ToList();
        }

        public async Task<M_ChatDto> M_CreateChatAsync(M_ChatDto M_chatDto, string userId)
        {
            var M_chatId = Guid.NewGuid().ToString();
            var M_chat = new M_Chat
            {
                M_Id = M_chatId,
                M_UnreadCount = M_chatDto.M_UnreadCount,
                M_Muted = M_chatDto.M_Muted,
                M_LastMessage = M_chatDto.M_LastMessage,
                M_LastMessageAt = string.IsNullOrEmpty(M_chatDto.M_LastMessageAt) ? null : DateTime.Parse(M_chatDto.M_LastMessageAt),
                M_ChatContacts = new List<M_ChatContact>()
            };

            M_chat.M_ChatContacts.AddRange(M_chatDto.M_ContactIds.Select(M_id => new M_ChatContact
            {
                M_ChatId = M_chatId,
                M_ContactId = M_id,
                M_UserId = userId
            }));

            M_context.M_Chats.Add(M_chat);
            await M_context.SaveChangesAsync();

            return new M_ChatDto
            {
                M_Id = M_chat.M_Id,
                M_ContactIds = M_chat.M_ChatContacts.Select(M_cc => M_cc.M_ContactId).ToList(),
                M_UnreadCount = M_chat.M_UnreadCount,
                M_Muted = M_chat.M_Muted,
                M_LastMessage = M_chat.M_LastMessage ?? "",
                M_LastMessageAt = M_chat.M_LastMessageAt?.ToString("o") ?? ""
            };
        }

        public async Task<List<M_MessageDto>> M_GetMessagesAsync(string M_chatId)
        {
            var messages = await M_context.M_Messages
                .Where(M_m => M_m.M_ChatId == M_chatId)
                .OrderBy(M_m => M_m.M_CreatedAt)
                .Select(M_m => new M_MessageDto
                {
                    M_Id = M_m.M_Id,
                    M_ChatId = M_m.M_ChatId,
                    M_ContactId = M_m.M_ContactId,
                    M_Value = M_m.M_Value,
                    M_CreatedAt = M_m.M_CreatedAt.ToString("o")
                })
                .ToListAsync();

            _logger.LogInformation("M_GetMessagesAsync [ChatId: {ChatId}] fetched {Count} messages: {Messages}",
                M_chatId, messages.Count, System.Text.Json.JsonSerializer.Serialize(
                    messages.Select(m => new { m.M_Id, m.M_Value, CreatedAt = string.IsNullOrEmpty(m.M_CreatedAt) ? "MISSING" : m.M_CreatedAt })));

            return messages;
        }

        public async Task M_DeleteChatAsync(string M_chatId)
        {
            var M_chat = await M_context.M_Chats.FindAsync(M_chatId);
            if (M_chat != null)
            {
                M_context.M_Chats.Remove(M_chat);
                await M_context.SaveChangesAsync();
                _logger.LogInformation("M_DeleteChatAsync [ChatId: {ChatId}] succeeded", M_chatId);
            }
        }

        public async Task<List<M_MessageDto>> M_SendMessageAsync(string M_chatId, string M_contactId, string M_message)
        {
            // Normalize double-prefixed guest IDs to prevent length-overflow exceptions
            if (!string.IsNullOrEmpty(M_contactId))
            {
                while (M_contactId.StartsWith("guest_guest_"))
                {
                    M_contactId = "guest_" + M_contactId.Substring(12);
                }
            }

            var M_chat = await M_context.M_Chats.FindAsync(M_chatId);
            if (M_chat == null)
            {
                _logger.LogError("M_SendMessageAsync: Chat not found [ChatId: {ChatId}]", M_chatId);
                throw new Exception("Chat not found.");
            }

            var contactExists = await M_context.M_Contacts.AnyAsync(c => c.M_Id == M_contactId);
            if (!contactExists)
            {
                _logger.LogInformation("M_SendMessageAsync: Provisioning missing contact tracking node for: {ContactId}", M_contactId);
                var newHumanContact = new M_Contact
                {
                    M_Id = M_contactId,
                    M_Name = "Me",
                    M_Avatar = "assets/images/avatars/brian-hughes.jpg",
                    M_Status = "online",
                    M_About = "Authenticated User Account Connection"
                };
                M_context.M_Contacts.Add(newHumanContact);

                await M_context.SaveChangesAsync();
            }

            var M_newMessage = new M_Message
            {
                M_Id = Guid.NewGuid().ToString(),
                M_ChatId = M_chatId,
                M_ContactId = M_contactId,
                M_Value = M_message,
                M_CreatedAt = DateTime.UtcNow
            };
            M_context.M_Messages.Add(M_newMessage);

            _logger.LogInformation("M_SendMessageAsync: Added user message [ChatId: {ChatId}, Id: {Id}, Value: {Value}, CreatedAt: {CreatedAt}]",
                M_chatId, M_newMessage.M_Id, M_newMessage.M_Value, M_newMessage.M_CreatedAt.ToString("o"));

            M_chat.M_LastMessage = M_message;
            M_chat.M_LastMessageAt = M_newMessage.M_CreatedAt;
            M_chat.M_UnreadCount++;

            // Safely strip any guest_ prefix for MessageProcessor GUID parsing
            string guidStringForProcessor = M_contactId;
            if (!string.IsNullOrEmpty(guidStringForProcessor))
            {
                while (guidStringForProcessor.StartsWith("guest_"))
                {
                    guidStringForProcessor = guidStringForProcessor.Substring(6);
                }
            }
            Guid contactGuid = Guid.TryParse(guidStringForProcessor, out var parsedContactGuid) ? parsedContactGuid : Guid.NewGuid();
            Guid chatGuid = Guid.TryParse(M_chatId, out var parsedChatGuid) ? parsedChatGuid : Guid.NewGuid();

            string eHumanResponse = EnvironmentPipeline.ProcessMessage(M_message, chatGuid, contactGuid);

            if (!string.IsNullOrEmpty(eHumanResponse))
            {
                var botMessage = new M_Message
                {
                    M_Id = Guid.NewGuid().ToString(),
                    M_ChatId = M_chatId,
                    M_ContactId = "c674b6e1-b846-4bba-824b-0b4df0cdec48",
                    M_Value = eHumanResponse,
                    M_CreatedAt = DateTime.UtcNow.AddSeconds(2)
                };
                M_context.M_Messages.Add(botMessage);

                _logger.LogInformation("M_SendMessageAsync: Added bot message [ChatId: {ChatId}, Id: {Id}, Value: {Value}, CreatedAt: {CreatedAt}]",
                    M_chatId, botMessage.M_Id, botMessage.M_Value, botMessage.M_CreatedAt.ToString("o"));

                M_chat.M_LastMessage = eHumanResponse;
                M_chat.M_LastMessageAt = botMessage.M_CreatedAt;
            }

            await M_context.SaveChangesAsync();

            var messages = await M_GetMessagesAsync(M_chatId);
            return messages;
        }

        public async Task<M_ProfileDto?> M_GetProfileAsync(string M_id)
        {
            return await M_context.M_Profiles
                .Where(M_p => M_p.M_Id == M_id)
                .Select(M_p => new M_ProfileDto
                {
                    M_Id = M_p.M_Id,
                    M_Name = M_p.M_Name,
                    M_Email = M_p.M_Email,
                    M_Avatar = M_p.M_Avatar,
                    M_About = M_p.M_About ?? "",
                    M_Status = M_p.M_Status ?? "offline"
                })
                .FirstOrDefaultAsync();
        }

        public async Task M_UpdateProfileAsync(M_ProfileDto M_profileDto)
        {
            var M_profile = await M_context.M_Profiles.FindAsync(M_profileDto.M_Id);
            if (M_profile == null)
                throw new Exception("Profile not found");

            M_profile.M_Name = M_profileDto.M_Name;
            M_profile.M_Email = M_profileDto.M_Email;
            M_profile.M_Avatar = M_profileDto.M_Avatar;
            M_profile.M_About = M_profileDto.M_About;
            M_profile.M_Status = M_profileDto.M_Status;

            await M_context.SaveChangesAsync();
        }

        public async Task CreateContactAsync(M_ContactDto M_contactDto, string? userId)
        {
            var M_contact = new M_Contact
            {
                M_Id = M_contactDto.M_Id,
                M_Avatar = M_contactDto.M_Avatar,
                M_Name = M_contactDto.M_Name,
                M_About = M_contactDto.M_About,
                M_Status = M_contactDto.M_Status ?? "offline",
                M_Title = M_contactDto.M_Details.M_Title,
                M_Company = M_contactDto.M_Details.M_Company,
                M_Birthday = string.IsNullOrEmpty(M_contactDto.M_Details.M_Birthday) ? null : DateTime.Parse(M_contactDto.M_Details.M_Birthday),
                M_Address = M_contactDto.M_Details.M_Address,
                M_IsSystem = false,
                M_IsPublic = false,
                M_UserId = userId, // Automatically stamps the authenticated user ID on creation!
                M_Emails = M_contactDto.M_Details.M_Emails.Select(M_item => new M_ContactEmail
                {
                    M_Id = Guid.NewGuid().ToString(),
                    M_ContactId = M_contactDto.M_Id,
                    M_Email = M_item.M_Email,
                    M_Label = M_item.M_Label
                }).ToList(),
                M_PhoneNumbers = M_contactDto.M_Details.M_PhoneNumbers.Select(M_item => new M_ContactPhoneNumber
                {
                    M_Id = Guid.NewGuid().ToString(),
                    M_ContactId = M_contactDto.M_Id,
                    M_Country = M_item.M_Country,
                    M_PhoneNumber = M_item.M_PhoneNumber,
                    M_Label = M_item.M_Label
                }).ToList(),
                M_Attachments = M_contactDto.M_Attachments.M_Media.Select(M_m => new M_ContactAttachment
                {
                    M_Id = Guid.NewGuid().ToString(),
                    M_ContactId = M_contactDto.M_Id,
                    M_Type = "media",
                    M_Value = M_m
                }).Concat(M_contactDto.M_Attachments.M_Docs.Select(M_d => new M_ContactAttachment
                {
                    M_Id = Guid.NewGuid().ToString(),
                    M_ContactId = M_contactDto.M_Id,
                    M_Type = "docs",
                    M_Value = M_d
                }).Concat(M_contactDto.M_Attachments.M_Links.Select(M_l => new M_ContactAttachment
                {
                    M_Id = Guid.NewGuid().ToString(),
                    M_ContactId = M_contactDto.M_Id,
                    M_Type = "links",
                    M_Value = M_l
                }))).ToList()
            };

            M_context.M_Contacts.Add(M_contact);
            await M_context.SaveChangesAsync();
        }
    }
}