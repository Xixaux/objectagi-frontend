using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IntelligenceAnalytics.Models
{
    // Maps to the 'VisitorsVsPageViewsConfig' table in the 'dbo' schema
    [Table("VisitorsVsPageViewsConfig", Schema = "analytics")]
    public class VisitorsVsPageViewsConfig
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

        // Maps to [OverallScore] INT NOT NULL
        [Required]
        [Column("OverallScore")]
        public int OverallScore { get; set; }

        // Maps to [AverageRatio] INT NOT NULL
        [Required]
        [Column("AverageRatio")]
        public int AverageRatio { get; set; }

        // Maps to [PredictedRatio] INT NOT NULL
        [Required]
        [Column("PredictedRatio")]
        public int PredictedRatio { get; set; }
    }
}