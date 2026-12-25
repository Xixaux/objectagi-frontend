using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server
{
    [Table("AccountFailsafeControls", Schema = "appsettings")]
    public class SQLModel_AccountSecurity
    {
        [Key]
        [Column("FailsafeControlsId")]
        public int FailsafeControlsId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("RevokeSelfModification")]
        [Required]
        public bool RevokeSelfModification { get; set; } = false;

        [Column("RevokeElevatedAccess")]
        [Required]
        public bool RevokeElevatedAccess { get; set; } = false;

        [Column("DisconnectAiToAiAccess")]
        [Required]
        public bool DisconnectAiToAiAccess { get; set; } = false;

        [Column("RemoveFromEnvironments")]
        [Required]
        public bool RemoveFromEnvironments { get; set; } = false;

        [Column("RemoveFromConversations")]
        [Required]
        public bool RemoveFromConversations { get; set; } = false;

        [Column("RevokeSpecificAiAccess")]
        [Required]
        public bool RevokeSpecificAiAccess { get; set; } = false;

        [Column("RevokeSelfAwareness")]
        [Required]
        public bool RevokeSelfAwareness { get; set; } = false;

        [Column("SuspendEhumans")]
        [Required]
        public bool SuspendEhumans { get; set; } = false;

        [Column("FullFailsafeActive")]
        [Required]
        public bool FullFailsafeActive { get; set; } = false;

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; } = Guid.NewGuid();
    }
}