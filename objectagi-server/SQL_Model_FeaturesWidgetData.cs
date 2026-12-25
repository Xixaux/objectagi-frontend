
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntelligenceAnalytics.Models
{
    [Table("FeaturesWidgetData", Schema = "analytics")]
    public class FeaturesWidgetData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("WidgetName")]
        public string WidgetName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("DataName")]
        public string DataName { get; set; } = string.Empty;

        [Required]
        [Column("DataCount")]
        public int DataCount { get; set; }

        [Required]
        [StringLength(255)]
        [Column("ExtraName")]
        public string ExtraName { get; set; } = string.Empty;

        [Required]
        [Column("ExtraCount")]
        public int ExtraCount { get; set; }

        [StringLength(500)]
        [Column("DetailText")]
        public string? DetailText { get; set; }
    }
}