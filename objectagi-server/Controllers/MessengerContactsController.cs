// File: FrontEndObjectAGI/Controllers/MessengerContactsController.cs
using Microsoft.AspNetCore.Mvc;
using M_Models.M_Dtos;
using M_Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessengerContactsController : ControllerBase
    {
        private readonly M_IMessengerRepository _repository;

        public MessengerContactsController(M_IMessengerRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                Console.WriteLine("Fetching contacts from messenger_app database");
                var mContacts = await _repository.M_GetContactsAsync();
                var contactDtos = mContacts.Select(c => MapToContactDto(c)).ToList();
                Console.WriteLine($"Retrieved {contactDtos.Count} contacts");
                return Ok(contactDtos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving contacts: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to retrieve contacts", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            try
            {
                Console.WriteLine($"Fetching contact with ID: {id}");
                var mContact = await _repository.M_GetContactAsync(id);
                if (mContact == null)
                {
                    Console.WriteLine("Contact not found");
                    return NotFound(new { message = "Contact not found" });
                }
                var contactDto = MapToContactDto(mContact);
                Console.WriteLine("Contact retrieved successfully");
                return Ok(contactDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving contact: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to retrieve contact", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ContactInputDto inputDto)
        {
            try
            {
                Console.WriteLine($"Creating contact: {inputDto.Name}");
                if (!ModelState.IsValid)
                {
                    Console.WriteLine($"ModelState invalid: {string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
                    return BadRequest(ModelState);
                }

                // Extract the user ID from token claims or fallback to default user ID
                var tokenUserId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                               ?? User?.FindFirst("sub")?.Value
                               ?? "af28b5f5-b8cd-4a31-b6d8-4494de99cd6d";

                var finalUserId = !string.IsNullOrEmpty(inputDto.UserId) ? inputDto.UserId : tokenUserId;

                var mContactDto = MapToMContactDto(inputDto, finalUserId);
                await _repository.CreateContactAsync(mContactDto, finalUserId);
                Console.WriteLine("Contact created successfully");
                var contactDto = MapToContactDto(mContactDto);
                return CreatedAtAction(nameof(Get), new { id = mContactDto.M_Id }, contactDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating contact: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to create contact", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] ContactInputDto inputDto)
        {
            try
            {
                Console.WriteLine($"Updating contact: {id}");
                if (id != inputDto.Id)
                {
                    return BadRequest(new { message = "ID mismatch" });
                }

                var tokenUserId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                               ?? User?.FindFirst("sub")?.Value
                               ?? "af28b5f5-b8cd-4a31-b6d8-4494de99cd6d";

                var finalUserId = !string.IsNullOrEmpty(inputDto.UserId) ? inputDto.UserId : tokenUserId;

                var mContactDto = MapToMContactDto(inputDto, finalUserId);
                await _repository.M_UpdateContactAsync(mContactDto);
                Console.WriteLine("Contact updated successfully");
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating contact: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to update contact", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                Console.WriteLine($"Deleting contact: {id}");
                await _repository.M_DeleteContactAsync(id);
                Console.WriteLine("Contact deleted successfully");
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting contact: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to delete contact", error = ex.Message });
            }
        }

        [HttpGet("countries")]
        public async Task<IActionResult> GetCountries()
        {
            try
            {
                Console.WriteLine("Fetching countries (returning empty as M_Contact has no Country)");
                return Ok(new List<CountryDto>());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving countries: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to retrieve countries", error = ex.Message });
            }
        }

        [HttpGet("tags")]
        public async Task<IActionResult> GetTags()
        {
            try
            {
                Console.WriteLine("Fetching tags");
                return Ok(new List<TagDto>());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving tags: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to retrieve tags", error = ex.Message });
            }
        }

        // Mapping methods
        private ContactDto MapToContactDto(M_ContactDto mContact)
        {
            return new ContactDto
            {
                Id = mContact.M_Id,
                Name = mContact.M_Name,
                Avatar = mContact.M_Avatar,
                Background = null,
                Email = mContact.M_Details.M_Emails.FirstOrDefault()?.M_Email,
                About = mContact.M_About,
                Status = mContact.M_Status,
                CountryId = null,
                Country = null,
                Emails = mContact.M_Details.M_Emails.Select(e => new ContactEmailDto
                {
                    Id = Guid.NewGuid().ToString(),
                    ContactId = mContact.M_Id,
                    Email = e.M_Email,
                    Label = e.M_Label
                }).ToList(),
                PhoneNumbers = mContact.M_Details.M_PhoneNumbers.Select(p => new ContactPhoneNumberDto
                {
                    Id = Guid.NewGuid().ToString(),
                    ContactId = mContact.M_Id,
                    Country = p.M_Country,
                    PhoneNumber = p.M_PhoneNumber,
                    Label = p.M_Label
                }).ToList(),
                ContactTags = new List<ContactTagDto>(),
                Title = mContact.M_Details.M_Title,
                Company = mContact.M_Details.M_Company,
                Birthday = mContact.M_Details.M_Birthday,
                Address = mContact.M_Details.M_Address,
                Notes = null
            };
        }

        private M_ContactDto MapToMContactDto(ContactInputDto inputDto, string userId)
        {
            return new M_ContactDto
            {
                M_Id = string.IsNullOrEmpty(inputDto.Id) ? Guid.NewGuid().ToString() : inputDto.Id,
                UserId = userId,
                M_Name = inputDto.Name ?? string.Empty,
                M_Avatar = inputDto.Avatar,
                M_About = inputDto.Notes ?? string.Empty,
                M_Status = "online",
                M_Details = new M_ContactDetailsDto
                {
                    M_Emails = inputDto.Emails?.Select(e => new M_ContactEmailDto
                    {
                        M_Email = e.Email ?? string.Empty,
                        M_Label = e.Label ?? string.Empty
                    }).ToList() ?? new List<M_ContactEmailDto>(),
                    M_PhoneNumbers = inputDto.PhoneNumbers?.Select(p => new M_ContactPhoneNumberDto
                    {
                        M_Country = p.Country ?? string.Empty,
                        M_PhoneNumber = p.PhoneNumber ?? string.Empty,
                        M_Label = p.Label ?? string.Empty
                    }).ToList() ?? new List<M_ContactPhoneNumberDto>(),
                    M_Title = inputDto.Title,
                    M_Company = inputDto.Company ?? string.Empty,
                    M_Birthday = inputDto.Birthday ?? string.Empty,
                    M_Address = inputDto.Address ?? string.Empty
                },
                M_Attachments = new M_ContactAttachmentsDto
                {
                    M_Media = new List<string>(),
                    M_Docs = new List<string>(),
                    M_Links = new List<string>()
                }
            };
        }
    }

    // DTOs to match front-end expectations (for responses)
    public class ContactDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Avatar { get; set; }
        public string Background { get; set; }
        public string Email { get; set; }
        public string About { get; set; }
        public string Status { get; set; }
        public string CountryId { get; set; }
        public CountryDto Country { get; set; }
        public List<ContactEmailDto> Emails { get; set; }
        public List<ContactPhoneNumberDto> PhoneNumbers { get; set; }
        public List<ContactTagDto> ContactTags { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Birthday { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
    }

    // DTO to match front-end payload (for POST/PUT requests)
    public class ContactInputDto
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public string Avatar { get; set; }
        public string Background { get; set; }
        public List<ContactEmailInputDto> Emails { get; set; }
        public List<ContactPhoneNumberInputDto> PhoneNumbers { get; set; }
        public List<ContactTagInputDto> ContactTags { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Birthday { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
    }

    public class ContactEmailInputDto
    {
        public string Id { get; set; }
        public string ContactId { get; set; }
        public string Email { get; set; }
        public string Label { get; set; }
    }

    public class ContactPhoneNumberInputDto
    {
        public string Id { get; set; }
        public string ContactId { get; set; }
        public string PhoneNumber { get; set; }
        public string Label { get; set; }
        public string Country { get; set; }
    }

    public class ContactTagInputDto
    {
        public string ContactId { get; set; }
        public string TagId { get; set; }
    }

    public class CountryDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Iso { get; set; }
        public string Code { get; set; }
        public string FlagImagePos { get; set; }
    }

    public class ContactEmailDto
    {
        public string Id { get; set; }
        public string ContactId { get; set; }
        public string Email { get; set; }
        public string Label { get; set; }
    }

    public class ContactPhoneNumberDto
    {
        public string Id { get; set; }
        public string ContactId { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string Label { get; set; }
    }

    public class ContactTagDto
    {
        public string ContactId { get; set; }
        public string TagId { get; set; }
        public TagDto Tag { get; set; }
    }

    public class TagDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
    }
}