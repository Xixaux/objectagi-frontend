using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IntelligenceAnalytics.Models
{
    // Maps to the 'OverdueWidgetData' table in the 'analytics' schema
    [Table("OverdueWidgetData", Schema = "analytics")]
    public class OverdueWidgetData
    {
        // Maps to [Id] INT IDENTITY (1, 1) NOT NULL (Primary Key)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        // Maps to [UserId] UUID NOT NULL (Tenant Isolation)
        [Required]
        [Column("UserId")]
        public Guid UserId { get; set; }

        // Maps to [WidgetName] VARCHAR (50) NOT NULL
        [Required]
        [StringLength(50)]
        [Column("WidgetName")]
        [NotNull]
        public string WidgetName { get; set; } = string.Empty;

        // Maps to [Title] VARCHAR (255) NOT NULL
        [Required]
        [StringLength(255)]
        [Column("Title")]
        [NotNull]
        public string Title { get; set; } = string.Empty;

        // Maps to [DataName] VARCHAR (255) NOT NULL
        [Required]
        [StringLength(255)]
        [Column("DataName")]
        [NotNull]
        public string DataName { get; set; } = string.Empty;

        // Maps to [DataCount] INT NOT NULL
        [Required]
        [Column("DataCount")]
        public int DataCount { get; set; }

        // Maps to [ExtraName] VARCHAR (255) NOT NULL
        [Required]
        [StringLength(255)]
        [Column("ExtraName")]
        [NotNull]
        public string ExtraName { get; set; } = string.Empty;

        // Maps to [ExtraCount] INT NOT NULL
        [Required]
        [Column("ExtraCount")]
        public int ExtraCount { get; set; }

        // Maps to [DetailText] VARCHAR (500) NULL
        [StringLength(500)]
        [Column("DetailText")]
        public string? DetailText { get; set; }
    }
}