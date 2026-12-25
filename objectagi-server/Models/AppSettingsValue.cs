using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntelligenceAnalytics.Models
{
    [Table("AppSettingsValues", Schema = "appsettings")]
    public class AppSettingsValue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("UserId")]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("SettingKey")]
        public string SettingKey { get; set; } = string.Empty;

        [Column("ValueJson")]
        public string ValueJson { get; set; } = "{}";

        [Column("LastUpdated")]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}