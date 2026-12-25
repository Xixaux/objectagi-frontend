using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("Subscriptions", Schema = "dbo")]
    public class Subscriptions
    {
        [Key]
        [Column("SubscriptionId")]
        public int SubscriptionId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("Plan")]
        [Required]
        [StringLength(20)]
        public string Plan { get; set; } = "team";

        [Column("RenewalDate")]
        public DateTime? RenewalDate { get; set; }

        [Column("MonthlyCost")]
        [Required]
        [Range(0, 99999999.99, ErrorMessage = "MonthlyCost must be between 0 and 99999999.99.")]
        public decimal MonthlyCost { get; set; } = 29.00m;

        [Column("Status")]
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        [Column("CancellationDate")]
        public DateTime? CancellationDate { get; set; }

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; }

        [Column("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; }
    }
}