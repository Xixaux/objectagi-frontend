using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IntelligenceAnalytics.Models
{
    // Maps to the 'NewVsReturning' table in the 'dbo' schema
    [Table("NewVsReturning", Schema = "analytics")]
    public class NewVsReturning
    {
        // Maps to [record_id] INT IDENTITY (1, 1) NOT NULL (Primary Key)
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("record_id")]
        public int RecordId { get; set; }

        // Maps to [unique_visitors] INT NOT NULL
        [Required]
        [Column("unique_visitors")]
        public int UniqueVisitors { get; set; }

        // Maps to [segment_label] VARCHAR (50) NOT NULL
        [Required]
        [StringLength(50)]
        [Column("segment_label")]
        [NotNull]
        public string SegmentLabel { get; set; } = string.Empty;

        // Maps to [percentage_value] INT NOT NULL
        [Required]
        [Column("percentage_value")]
        public int PercentageValue { get; set; }

        // Maps to [record_date] DATE DEFAULT (getdate()) NULL
        [Column("record_date", TypeName = "date")]
        public DateOnly? RecordDate { get; set; } // Using DateOnly for SQL DATE
    }
}