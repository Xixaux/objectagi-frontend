using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Data;
using IntelligenceAnalytics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligenceAnalytics.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppSettingsController : ControllerBase
    {
        private readonly ApplicationDbContextAppSettings _context;

        public AppSettingsController(ApplicationDbContextAppSettings context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all setting definitions and merges them with the specific user's saved values.
        /// </summary>
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetSettings(int userId)
        {
            // 1. Get all definitions (the blueprint for the settings page)
            var definitions = await _context.AppSettingsDefinitions
                .OrderBy(d => d.Section)
                .ThenBy(d => d.Order)
                .ToListAsync();

            // 2. Get the specific values saved by this user
            var userValues = await _context.AppSettingsValues
                .Where(v => v.UserId == userId)
                .ToDictionaryAsync(v => v.SettingKey, v => v.ValueJson);

            // 3. Merge them so the frontend knows the label, control type, AND the current value
            var response = definitions.Select(d => new
            {
                d.Section,
                d.SettingKey,
                d.Label,
                d.ControlType,
                d.HelperText,
                d.IsRequired,
                d.Options, // JSON string from seeder
                Value = userValues.ContainsKey(d.SettingKey) ? userValues[d.SettingKey] : d.DefaultValue
            });

            return Ok(response);
        }

        /// <summary>
        /// Updates or creates a user setting value.
        /// </summary>
        [HttpPost("save")]
        public async Task<IActionResult> SaveSetting([FromBody] AppSettingsValue update)
        {
            if (update == null || string.IsNullOrEmpty(update.SettingKey))
            {
                return BadRequest("Invalid setting data.");
            }

            var existing = await _context.AppSettingsValues
                .FirstOrDefaultAsync(v => v.UserId == update.UserId && v.SettingKey == update.SettingKey);

            if (existing != null)
            {
                existing.ValueJson = update.ValueJson;
                existing.LastUpdated = DateTime.UtcNow;
                _context.AppSettingsValues.Update(existing);
            }
            else
            {
                update.LastUpdated = DateTime.UtcNow;
                _context.AppSettingsValues.Add(update);
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = $"Setting '{update.SettingKey}' saved." });
        }

        /// <summary>
        /// Batch save multiple settings at once.
        /// </summary>
        [HttpPost("save-batch")]
        public async Task<IActionResult> SaveBatchSettings([FromBody] List<AppSettingsValue> updates)
        {
            if (updates == null || !updates.Any()) return BadRequest("No settings provided.");

            foreach (var update in updates)
            {
                var existing = await _context.AppSettingsValues
                    .FirstOrDefaultAsync(v => v.UserId == update.UserId && v.SettingKey == update.SettingKey);

                if (existing != null)
                {
                    existing.ValueJson = update.ValueJson;
                    existing.LastUpdated = DateTime.UtcNow;
                }
                else
                {
                    update.LastUpdated = DateTime.UtcNow;
                    _context.AppSettingsValues.Add(update);
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, count = updates.Count });
        }
    }
}