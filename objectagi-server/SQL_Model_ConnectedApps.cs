using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("ConnectedApps", Schema = "dbo")]
    public class ConnectedApps
    {
        [Key]
        [Column("ConnectedAppId")]
        public int ConnectedAppId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("AppName")]
        [Required]
        [StringLength(100)]
        public string AppName { get; set; }

        [Column("ConnectedAt")]
        [Required]
        public DateTime ConnectedAt { get; set; }

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; }
    }
}