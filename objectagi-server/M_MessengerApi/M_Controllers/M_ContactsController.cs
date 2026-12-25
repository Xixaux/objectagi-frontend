using M_Models.M_Dtos;
using M_Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace M_Controllers
{
    [Route("api/M_messenger/contacts")]
    [ApiController]
    public class M_ContactsController : ControllerBase
    {
        private readonly M_IMessengerRepository _repository;

        public M_ContactsController(M_IMessengerRepository repository)
        {
            _repository = repository;
        }

        private bool IsGuestUser()
        {
            // Check for real logged-in user from token claims
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? User?.FindFirst("sub")?.Value;

            // If user ID is missing, check if an X-Guest-Id header exists or consider them a guest
            if (!string.IsNullOrEmpty(userId))
            {
                return false;
            }

            return true;
        }

        [HttpGet]
        public async Task<ActionResult<List<M_ContactDto>>> M_GetContacts()
        {
            bool isGuest = IsGuestUser();
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? User?.FindFirst("sub")?.Value;

            var contacts = await _repository.M_GetContactsAsync(isGuest, userId);
            return Ok(contacts);
        }

        [HttpGet("{M_id}")]
        public async Task<ActionResult<M_ContactDto>> M_GetContact(string M_id)
        {
            var contact = await _repository.M_GetContactAsync(M_id);
            return contact != null ? Ok(contact) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<M_ContactDto>> M_CreateContact([FromBody] M_ContactDto contactDto)
        {
            if (contactDto == null || string.IsNullOrEmpty(contactDto.M_Id) || string.IsNullOrEmpty(contactDto.M_Name))
            {
                return BadRequest(new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "One or more validation errors occurred.",
                    status = 400,
                    errors = new
                    {
                        M_Id = string.IsNullOrEmpty(contactDto?.M_Id) ? new[] { "The M_Id field is required." } : null,
                        M_Name = string.IsNullOrEmpty(contactDto?.M_Name) ? new[] { "The M_Name field is required." } : null
                    }
                });
            }

            try
            {
                // Extract the user ID from the active token claims
                var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User?.FindFirst("sub")?.Value;

                await _repository.CreateContactAsync(contactDto, userId);
                return CreatedAtAction(nameof(M_GetContact), new { M_id = contactDto.M_Id }, contactDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    title = "An error occurred while processing the request.",
                    status = 500,
                    errors = new { Message = ex.Message }
                });
            }
        }

        [HttpPut("{MId}")]
        public async Task<IActionResult> M_UpdateContact(string MId, M_ContactDto contactDto)
        {
            if (MId != contactDto.M_Id)
                return BadRequest("Contact ID mismatch");

            try
            {
                await _repository.M_UpdateContactAsync(contactDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    title = "An error occurred while processing the request.",
                    status = 500,
                    errors = new { Message = ex.Message }
                });
            }
        }

        [HttpDelete("{M_id}")]
        public async Task<IActionResult> M_DeleteContact(string M_id)
        {
            try
            {
                await _repository.M_DeleteContactAsync(M_id);
                return NoContent();
            }
            catch (Exception ex)
            {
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
}