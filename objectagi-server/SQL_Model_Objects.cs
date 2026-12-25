using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("Objects", Schema = "dbo")]
    public class Objects
    {
        [Key]
        [Column("ObjectId")]
        public int ObjectId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("Name")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Column("Icon")]
        [Required]
        [StringLength(100)]
        public string Icon { get; set; }

        [Column("Visibility")]
        [Required]
        [StringLength(20)]
        public string Visibility { get; set; } = "Me Only";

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