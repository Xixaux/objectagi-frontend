using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("AccountUserProfiles", Schema = "dbo")]
    public class AccountUserProfiles
    {
        [Key]
        [Column("UserProfileId")]
        public int UserProfileId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("Name")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Column("Title")]
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Column("Company")]
        [Required]
        [StringLength(100)]
        public string Company { get; set; }

        [Column("About")]
        [Required]
        public string About { get; set; }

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

        [Column("AvatarUrl")]
        [StringLength(255)]
        public string? AvatarUrl { get; set; }

        [Column("UserGuid")]
        [Required]
        public Guid UserGuid { get; set; }
    }
}