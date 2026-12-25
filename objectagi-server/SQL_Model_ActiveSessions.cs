using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("ActiveSessions", Schema = "dbo")]
    public class ActiveSessions
    {
        [Key]
        [Column("SessionId")]
        public int SessionId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("StartedAt")]
        [Required]
        public DateTime StartedAt { get; set; }

        [Column("LastActivity")]
        [Required]
        public DateTime LastActivity { get; set; }

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; }
    }
}