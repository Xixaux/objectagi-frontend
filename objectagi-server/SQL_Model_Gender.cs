using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System;

namespace IntelligenceAnalytics.Models
{
    // FIX: Updated Schema from "dbo" to "analytics" to match PostgreSQL
    [Table("Gender", Schema = "analytics")] 
    public class Gender
    {
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("record_id")]
        public int RecordId { get; set; }

        [Required]
        [Column("unique_visitors")]
        public int UniqueVisitors { get; set; }

        [Required]
        [StringLength(50)]
        [Column("segment_label")]
        [NotNull]
        public string SegmentLabel { get; set; } = string.Empty;

        [Required]
        [Column("percentage_value")]
        public int PercentageValue { get; set; }

        [Column("record_date", TypeName = "date")]
        public DateOnly? RecordDate { get; set; } 
    }
}