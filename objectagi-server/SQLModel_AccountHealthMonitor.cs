using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server
{
    [Table("AccountHealthMonitor", Schema = "interface")]
    public class SQLModel_AccountHealthMonitor
    {
        [Key]
        [Column("MonitorID")]
        public Guid MonitorID { get; set; } = Guid.NewGuid();

        [Required]
        [Column("UserID")]
        public Guid UserID { get; set; }

        [Required]
        [Column("AccountId")]
        public Guid AccountId { get; set; }

        [Required]
        [Column("TotalQueries")]
        public int TotalQueries { get; set; }

        [Column("TotalQueriesText")]
        public string? TotalQueriesText { get; set; }

        [Required]
        [Column("DataArtifactsQuota", TypeName = "numeric(5,2)")]
        public decimal DataArtifactsQuota { get; set; }

        [Column("DataArtifactsQuotaText")]
        public string? DataArtifactsQuotaText { get; set; }

        [Required]
        [Column("eHumanDeployments")]
        public int EHumanDeployments { get; set; }

        [Column("eHumanDeploymentsText")]
        public string? EHumanDeploymentsText { get; set; }

        [Required]
        [Column("OpenSessionsMemoryMB", TypeName = "numeric(10,2)")]
        public decimal OpenSessionsMemoryMB { get; set; }

        [Column("OpenSessionsText")]
        public string? OpenSessionsText { get; set; }

        [Required]
        [Column("EnvironmentResourcesMemoryMB", TypeName = "numeric(10,2)")]
        public decimal EnvironmentResourcesMemoryMB { get; set; }

        [Column("EnvironmentResourcesText")]
        public string? EnvironmentResourcesText { get; set; }

        [Required]
        [Column("TotalSessionTimeMB", TypeName = "numeric(10,2)")]
        public decimal TotalSessionTimeMB { get; set; }

        [Column("TotalSessionTimeText")]
        public string? TotalSessionTimeText { get; set; }

        [Required]
        [Column("RecordedAt")]
        public DateTimeOffset RecordedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}