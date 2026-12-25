using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("AccountOverview", Schema = "appsettings")]
    public class SQLModel_AccountOverview
    {
        [Key]
        [Column("AccountOverviewId")]
        public int AccountOverviewId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("Name")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Column("Username")]
        [Required]
        [StringLength(100)]
        public string Username { get; set; }

        [Column("Title")]
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Column("Company")]
        [Required]
        [StringLength(100)]
        public string Company { get; set; }

        [Column("Notes")]
        [Required]
        public string Notes { get; set; }

        [Column("Email")]
        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Column("PhoneNumber")]
        [Required]
        [StringLength(50)]
        public string PhoneNumber { get; set; }

        [Column("Country")]
        [Required]
        [StringLength(100)]
        public string Country { get; set; }

        [Column("Language")]
        [Required]
        [StringLength(50)]
        public string Language { get; set; }

        [Column("PrimaryUse")]
        [Required]
        [StringLength(50)]
        public string PrimaryUse { get; set; }

        [Column("Industry")]
        [Required]
        [StringLength(50)]
        public string Industry { get; set; }

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; } = Guid.NewGuid();
    }
}