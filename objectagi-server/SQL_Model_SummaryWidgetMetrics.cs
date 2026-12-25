using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IntelligenceAnalytics.Models
{
    // Maps to the 'SummaryWidgetMetrics' table in the 'dbo' schema
    [Table("SummaryWidgetMetrics", Schema = "analytics")]
    public class SummaryWidgetMetrics
    {
        // Maps to [MetricId] INT IDENTITY (1, 1) NOT NULL (Primary Key)
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MetricId")]
        public int MetricId { get; set; }

        // Maps to [WidgetConfigId] INT NOT NULL (Foreign Key)
        [Required]
        [Column("WidgetConfigId")]
        public int WidgetConfigId { get; set; }

        // Maps to [RangeKey] NVARCHAR (3) NOT NULL
        [Required]
        [StringLength(3)]
        [Column("RangeKey")]
        [NotNull]
        public string RangeKey { get; set; } = string.Empty;

        // Maps to [DataCount] INT NOT NULL
        [Required]
        [Column("DataCount")]
        public int DataCount { get; set; }

        // Maps to [ExtraCount] NVARCHAR (10) NULL
        [StringLength(10)]
        [Column("ExtraCount")]
        public string? ExtraCount { get; set; }

        // Navigation Property: A metric belongs to one configuration
        [ForeignKey(nameof(WidgetConfigId))]
        public virtual SummaryWidgetConfig WidgetConfig { get; set; } = null!;
    }
}