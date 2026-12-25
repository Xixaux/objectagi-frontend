using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("AccountSecurityCredentials", Schema = "dbo")]
    public class AccountSecurityCredentials
    {
        [Key]
        [Column("CredentialId")]
        public int CredentialId { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("PasswordHash")]
        [Required]
        [StringLength(256)]
        public string PasswordHash { get; set; }

        [Column("LastPasswordUpdate")]
        public DateTime? LastPasswordUpdate { get; set; }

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