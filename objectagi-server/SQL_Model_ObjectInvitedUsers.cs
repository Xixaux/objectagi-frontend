using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("ObjectInvitedUsers", Schema = "dbo")]
    public class ObjectInvitedUsers
    {
        [Key]
        [Column("ObjectInvitedUserId")]
        public int ObjectInvitedUserId { get; set; }

        [Column("ObjectId")]
        [Required]
        public int ObjectId { get; set; }

        [Column("InvitedUserEmail")]
        [Required]
        [StringLength(100)]
        public string InvitedUserEmail { get; set; }

        [Column("CreatedAt")]
        [Required]
        public DateTime CreatedAt { get; set; }
    }
}