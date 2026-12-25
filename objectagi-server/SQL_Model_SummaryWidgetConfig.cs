using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IntelligenceAnalytics.Models
{
    // Maps to the 'SummaryWidgetConfig' table in the 'dbo' schema
    [Table("SummaryWidgetConfig", Schema = "analytics")]
    public class SummaryWidgetConfig
    {
        // Maps to [WidgetId] INT IDENTITY (1, 1) NOT NULL (Primary Key)
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("WidgetId")]
        public int WidgetId { get; set; }

        // Maps to [WidgetName] NVARCHAR (50) NOT NULL (Unique Index)
        [Required]
        [StringLength(50)]
        [Column("WidgetName")]
        [NotNull]
        public string WidgetName { get; set; } = string.Empty;

        // Maps to [DataName] NVARCHAR (255) NOT NULL
        [Required]
        [StringLength(255)]
        [Column("DataName")]
        [NotNull]
        public string DataName { get; set; } = string.Empty;

        // Maps to [ExtraName] NVARCHAR (255) NOT NULL
        [Required]
        [StringLength(255)]
        [Column("ExtraName")]
        [NotNull]
        public string ExtraName { get; set; } = string.Empty;

        // Maps to [RangeLabel_DY] NVARCHAR (50) NOT NULL (Day/Year)
        [Required]
        [StringLength(50)]
        [Column("RangeLabel_DY")]
        [NotNull]
        public string RangeLabelDY { get; set; } = string.Empty;

        // Maps to [RangeLabel_DT] NVARCHAR (50) NOT NULL (Day/Total)
        [Required]
        [StringLength(50)]
        [Column("RangeLabel_DT")]
        [NotNull]
        public string RangeLabelDT { get; set; } = string.Empty;

        // Maps to [RangeLabel_DTM] NVARCHAR (50) NOT NULL (Day/Total/Month)
        [Required]
        [StringLength(50)]
        [Column("RangeLabel_DTM")]
        [NotNull]
        public string RangeLabelDTM { get; set; } = string.Empty;

        // Maps to [CurrentRange] NVARCHAR (3) NOT NULL
        [Required]
        [StringLength(3)]
        [Column("CurrentRange")]
        [NotNull]
        public string CurrentRange { get; set; } = string.Empty;

        // Maps to [DetailText] NVARCHAR (500) NULL
        [StringLength(500)]
        [Column("DetailText")]
        public string? DetailText { get; set; }

        // Navigation Property: One configuration can have many metrics
        public virtual ICollection<SummaryWidgetMetrics> Metrics { get; set; } = new List<SummaryWidgetMetrics>();
    }
}