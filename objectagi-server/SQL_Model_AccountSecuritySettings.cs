using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("AccountSecuritySettings", Schema = "dbo")]
    public class AccountSecuritySettings
    {
        [Key]
        [Column("SecuritySettingsId")]
        public int SecuritySettingsId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("TwoStepVerification")]
        [Required]
        public bool TwoStepVerification { get; set; } = false;

        [Column("EnableHardwareKey")]
        [Required]
        public bool EnableHardwareKey { get; set; } = false;

        [Column("EnforcePasswordHistory")]
        [Required]
        public bool EnforcePasswordHistory { get; set; } = true;

        [Column("GeoLoginRestriction")]
        [Required]
        public bool GeoLoginRestriction { get; set; } = false;

        [Column("NotificationOnUnusualActivity")]
        [Required]
        public bool NotificationOnUnusualActivity { get; set; } = true;

        [Column("RequireSessionReauth")]
        [Required]
        public bool RequireSessionReauth { get; set; } = false;

        [Column("ForceLogoutOnIPChange")]
        [Required]
        public bool ForceLogoutOnIPChange { get; set; } = false;

        [Column("BlockPublicAPIAccess")]
        [Required]
        public bool BlockPublicAPIAccess { get; set; } = false;

        [Column("AutoLockScreen")]
        [Required]
        public bool AutoLockScreen { get; set; } = true;

        [Column("DataEncryptionEnabled")]
        [Required]
        public bool DataEncryptionEnabled { get; set; } = true;

        [Column("SsoOnlyMode")]
        [Required]
        public bool SsoOnlyMode { get; set; } = false;

        [Column("PasswordlessLogin")]
        [Required]
        public bool PasswordlessLogin { get; set; } = false;

        [Column("SecurityReportsEmail")]
        [Required]
        [StringLength(100)]
        public string SecurityReportsEmail { get; set; } = "alerts@userdomain.com";

        [Column("MaxFailedAttempts")]
        [Required]
        [Range(1, 99)]
        public int MaxFailedAttempts { get; set; } = 5;

        [Column("PasswordExpiryDays")]
        [Required]
        [Range(0, int.MaxValue)]
        public int PasswordExpiryDays { get; set; } = 0;

        [Column("AuditLogRetention")]
        [Required]
        [StringLength(10)]
        public string AuditLogRetention { get; set; } = "365";

        [Column("DataLeakMonitoring")]
        [Required]
        public bool DataLeakMonitoring { get; set; } = true;

        [Column("FailsafeActive")]
        [Required]
        public bool FailsafeActive { get; set; } = false;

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