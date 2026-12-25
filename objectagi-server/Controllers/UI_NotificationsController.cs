using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Data;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UI_NotificationsController : ControllerBase
    {
        private readonly UI_NotificationsContext _context;

        public UI_NotificationsController(UI_NotificationsContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: api/UI_Notifications
        /// Returns all notifications, newest first.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UI_Notification>>> GetNotifications()
        {
            return await _context.Notifications
                .OrderByDescending(n => n.InitiateDate)
                .ToListAsync();
        }

        /// <summary>
        /// GET: api/UI_Notifications/{id}
        /// Get a specific notification by its NotificationID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<UI_Notification>> GetNotification(Guid id)
        {
            var notification = await _context.Notifications.FindAsync(id);

            if (notification == null)
            {
                return NotFound();
            }

            return notification;
        }

        /// <summary>
        /// GET: api/UI_Notifications/category/{category}
        /// Returns notifications filtered by category
        /// </summary>
        [HttpGet("category/{category}")]
        public async Task<ActionResult<IEnumerable<UI_Notification>>> GetNotificationsByCategory(string category)
        {
            return await _context.Notifications
                .Where(n => n.Category == category)
                .OrderByDescending(n => n.InitiateDate)
                .ToListAsync();
        }

        /// <summary>
        /// POST: api/UI_Notifications
        /// Create a new notification
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<UI_Notification>> CreateNotification(UI_Notification notification)
        {
            if (notification.NotificationId == Guid.Empty)
            {
                notification.NotificationId = Guid.NewGuid();
            }

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNotification), new { id = notification.NotificationId }, notification);
        }

        /// <summary>
        /// PATCH: api/UI_Notifications/{id}/status
        /// Quickly update the status (e.g., from 'Active' to 'Completed')
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] string newStatus)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return NotFound();

            notification.Status = newStatus;

            if (newStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
                newStatus.Equals("Dismissed", StringComparison.OrdinalIgnoreCase))
            {
                notification.EndDate = DateTimeOffset.UtcNow;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// DELETE: api/UI_Notifications/{id}
        /// Remove a notification from the feed
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(Guid id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return NotFound();

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}