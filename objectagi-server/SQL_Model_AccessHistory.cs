using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("AccessHistory", Schema = "dbo")]
    public class AccessHistory
    {
        [Key]
        [Column("AccessHistoryId")]
        public int AccessHistoryId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("LoginDate")]
        [Required]
        public DateTime LoginDate { get; set; }

        [Column("Location")]
        public string? Location { get; set; }

        [Column("Device")]
        public string? Device { get; set; }

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; }
    }
}