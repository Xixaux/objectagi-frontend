using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    /// <summary>
    /// Entity Framework model that maps to the table in the 'spatial' schema.
    /// Table name is lowercase to match what was created in DBeaver.
    /// </summary>
    [Table("spatialenvironment_three", Schema = "spatial")]
    public class SpatialEnvironment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Explicitly map the UserID column from PostgreSQL
        [Column("UserID")]
        public Guid? UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ShapeType { get; set; } = "sphere";

        [Required]
        [MaxLength(100)]
        public string Label { get; set; } = string.Empty;

        [Required]
        public float X { get; set; }

        [Required]
        public float Y { get; set; }

        [Required]
        public float Z { get; set; }

        public float? Size { get; set; }

        [MaxLength(7)]
        public string? ColorHex { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}