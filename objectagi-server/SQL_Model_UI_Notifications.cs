using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("UI_Notifications", Schema = "interface")]
    public class UI_Notification
    {
        [Key]
        [Column("NotificationID")]
        public Guid NotificationId { get; set; }

        [Column("Title")]
        public string Title { get; set; } = string.Empty;

        [Column("Message")]
        public string Message { get; set; } = string.Empty;

        [Column("Category")]
        public string? Category { get; set; }

        [Column("Author")]
        public string? Author { get; set; }

        [Column("InitiateDate")]
        public DateTimeOffset InitiateDate { get; set; } = DateTimeOffset.UtcNow;

        [Column("EndDate")]
        public DateTimeOffset? EndDate { get; set; }

        [Column("Status")]
        public string Status { get; set; } = "Active";
    }
}