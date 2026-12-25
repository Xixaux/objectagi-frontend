using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("PrivacySettings", Schema = "appsettings")] // Fixed schema name
    public class PrivacySettings
    {
        [Key]
        [Column("PrivacySettingsId")]
        public int PrivacySettingsId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("IsAgiPublic")]
        [Required]
        public bool IsAgiPublic { get; set; } = false;

        [Column("AllowEhumansPublic")]
        [Required]
        public bool AllowEhumansPublic { get; set; } = false;

        [Column("HideCreatedObjects")]
        [Required]
        public bool HideCreatedObjects { get; set; } = false;

        [Column("HideTerminatedUsers")]
        [Required]
        public bool HideTerminatedUsers { get; set; } = true;

        [Column("HideCreatedUsers")]
        [Required]
        public bool HideCreatedUsers { get; set; } = false;

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; }

        [Column("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; }
    }
}