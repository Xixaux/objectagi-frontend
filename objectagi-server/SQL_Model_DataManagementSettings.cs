using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("DataManagementSettings", Schema = "appsettings")]
    public class DataManagementSettings
    {
        [Key]
        [Column("DataManagementSettingsId")]
        public int DataManagementSettingsId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("AutoDeleteAfterDays")]
        [Required]
        [StringLength(10)]
        public string AutoDeleteAfterDays { get; set; } = "never";

        [Column("DefaultDataVisibility")]
        [Required]
        [StringLength(20)]
        public string DefaultDataVisibility { get; set; } = "team";

        [Column("SessionTimeoutHours")]
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "SessionTimeoutHours must be at least 1.")]
        public int SessionTimeoutHours { get; set; } = 24;

        [Column("DelegateUserId")]
        public int? DelegateUserId { get; set; }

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