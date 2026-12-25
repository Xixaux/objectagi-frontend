using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace IntelligenceAnalytics.Models
{
    // FIX: Updated Schema from "dbo" to "analytics" to match PostgreSQL
    [Table("Age", Schema = "analytics")] 
    public class Age
    {
        // Maps to [record_id] in Postgres
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("record_id")]
        public int RecordId { get; set; }

        // Maps to [unique_visitors] in Postgres
        [Required]
        [Column("unique_visitors")]
        public int UniqueVisitors { get; set; }

        // Maps to [segment_label] in Postgres
        [Required]
        [StringLength(50)]
        [Column("segment_label")]
        public string SegmentLabel { get; set; } = string.Empty;

        // Maps to [percentage_value] in Postgres
        [Required]
        [Column("percentage_value")]
        public int PercentageValue { get; set; }

        // Maps to [record_date] in Postgres
        [Column("record_date", TypeName = "date")]
        public DateOnly? RecordDate { get; set; }
    }
}