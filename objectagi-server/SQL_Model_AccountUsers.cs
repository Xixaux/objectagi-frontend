using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("AccountUsers", Schema = "dbo")]
    public class AccountUsers
    {
        [Key]
        [Column("UserId")]
        public int UserId { get; set; }

        [Column("Username")]
        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Column("Email")]
        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Column("PhoneNumber")]
        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Column("AccountCreationDate")]
        [Required]
        public DateTime AccountCreationDate { get; set; }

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