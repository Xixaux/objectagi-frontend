using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IntelligenceAnalytics.Models
{
    // Maps to the 'Conversions' table in the 'dbo' schema
    [Table("Conversions", Schema = "analytics")]
    // Renamed the class from Conversations_Widget to the correct ConversionsWidget
    public class ConversionsWidget
    {
        // Maps to [conversion_id] INT IDENTITY (1, 1) NOT NULL (Primary Key)
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("conversion_id")]
        public int ConversionId { get; set; }

        // Maps to [summary_amount] INT NOT NULL
        [Required]
        [Column("summary_amount")]
        public int SummaryAmount { get; set; }

        // Maps to [time_period_label] VARCHAR (50) NOT NULL
        [Required]
        [StringLength(50)]
        [Column("time_period_label")]
        [NotNull]
        public string TimePeriodLabel { get; set; } = string.Empty;

        // Maps to [conversion_count] INT NOT NULL
        [Required]
        [Column("conversion_count")]
        public int ConversionCount { get; set; }
        
        // Maps to [series_name] VARCHAR (50) NOT NULL
        [Required]
        [StringLength(50)]
        [Column("series_name")]
        [NotNull]
        public string SeriesName { get; set; } = string.Empty;

        // Maps to [record_date] DATE DEFAULT (getdate()) NULL
        [Column("record_date", TypeName = "date")]
        public DateOnly? RecordDate { get; set; }
    }
}
