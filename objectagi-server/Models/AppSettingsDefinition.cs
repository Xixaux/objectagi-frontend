using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntelligenceAnalytics.Models
{
    [Table("AppSettingsDefinitions", Schema = "appsettings")]
    public class AppSettingsDefinition
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Section")]
        public string Section { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("SettingKey")]
        public string SettingKey { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("Label")]
        public string Label { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("ControlType")]
        public string ControlType { get; set; } = string.Empty;

        [Column("Options")]
        public string? Options { get; set; }           // JSON string for select/radio options

        [Column("DefaultValue")]
        public string? DefaultValue { get; set; }

        [Column("IsRequired")]
        public bool IsRequired { get; set; }

        [Column("Order")]
        public int Order { get; set; } = 0;

        [Column("HelperText")]
        [StringLength(500)]
        public string? HelperText { get; set; }
    }
}