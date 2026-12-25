using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IntelligenceAnalytics.Models
{
    // Maps to the 'Visits' table in the 'dbo' schema
    [Table("Visits", Schema = "analytics")]
    public class Visits
    {
        // Maps to [visit_id] INT IDENTITY (1, 1) NOT NULL (Primary Key)
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("visit_id")]
        public int VisitId { get; set; }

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

        // Maps to [visit_count] INT NOT NULL
        [Required]
        [Column("visit_count")]
        public int VisitCount { get; set; }
        
        // Maps to [series_name] VARCHAR (50) NOT NULL
        [Required]
        [StringLength(50)]
        [Column("series_name")]
        [NotNull]
        public string SeriesName { get; set; } = string.Empty;

        // Maps to [record_date] DATE DEFAULT (getdate()) NULL
        [Column("record_date", TypeName = "date")]
        public DateOnly? RecordDate { get; set; } // Using DateOnly for SQL DATE
    }
}