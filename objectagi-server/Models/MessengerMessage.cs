using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("MessengerMessages")]
    public class MessengerMessage
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("chatId")]
        public Guid ChatId { get; set; }

        [Required]
        [Column("contactId")]
        public Guid ContactId { get; set; }

        [Required]
        [Column("value")]
        public string Value { get; set; }

        [Required]
        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}