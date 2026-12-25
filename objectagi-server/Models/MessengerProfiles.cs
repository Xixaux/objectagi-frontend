using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("messenger_profiles")]
    public class MessengerProfile
    {
        [Key]
        [Column("id")]
        [MaxLength(36)]
        public string Id { get; set; }

        [Required]
        [Column("name")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [Column("email")]
        [MaxLength(255)]
        public string Email { get; set; }

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; }

        [Column("avatar")]
        [MaxLength(100)]
        public string Avatar { get; set; }

        [Column("about")]
        [MaxLength(255)]
        public string About { get; set; }
    }
}