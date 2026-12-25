using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.M_MessengerApi;
using FrontEndObjectAGI.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralSettingsController : ControllerBase
    {
        private readonly DBContext_AccountOverview _context;

        public GeneralSettingsController(DBContext_AccountOverview context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var settings = await _context.AccountOverviews.FirstOrDefaultAsync();
            if (settings == null)
            {
                return Ok(new SQLModel_AccountOverview());
            }
            return Ok(settings);
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var settings = await _context.AccountOverviews
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (settings == null)
            {
                return Ok(new SQLModel_AccountOverview { UserId = userId });
            }
            return Ok(settings);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SQLModel_AccountOverview incomingData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingRecord = await _context.AccountOverviews
                .FirstOrDefaultAsync(x => x.UserId == incomingData.UserId);

            if (existingRecord == null)
            {
                incomingData.CreatedAt = DateTime.UtcNow;
                incomingData.UserGuid = incomingData.UserGuid == Guid.Empty ? Guid.NewGuid() : incomingData.UserGuid;
                _context.AccountOverviews.Add(incomingData);
            }
            else
            {
                existingRecord.Name = incomingData.Name;
                existingRecord.Username = incomingData.Username;
                existingRecord.Title = incomingData.Title;
                existingRecord.Company = incomingData.Company;
                existingRecord.Notes = incomingData.Notes;
                existingRecord.Email = incomingData.Email;
                existingRecord.PhoneNumber = incomingData.PhoneNumber;
                existingRecord.Country = incomingData.Country;
                existingRecord.Language = incomingData.Language;
                existingRecord.PrimaryUse = incomingData.PrimaryUse;
                existingRecord.Industry = incomingData.Industry;
                existingRecord.UpdatedAt = DateTime.UtcNow;

                _context.AccountOverviews.Update(existingRecord);
            }

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Form submitted successfully" });
        }
    }
}