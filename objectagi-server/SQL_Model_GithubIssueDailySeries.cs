using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntelligenceAnalytics.Models
{
    [Table("GithubIssueDailySeries", Schema = "analytics")]
    public class GithubIssueDailySeries
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("series_data_id")]
        public int SeriesDataId { get; set; }

        [Required]
        [Column("UserId")]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("time_range_key")]
        public string TimeRangeKey { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Column("day_label")]
        public string DayLabel { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("series_name")]
        public string SeriesName { get; set; } = string.Empty;

        [Required]
        [Column("issue_count")]
        public int IssueCount { get; set; }

        [Column("record_date", TypeName = "date")]
        public DateOnly? RecordDate { get; set; }
    }
}