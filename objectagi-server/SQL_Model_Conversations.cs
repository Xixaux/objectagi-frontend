using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("chats")]
    public class MessengerChat
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("unreadCount")]
        [Required]
        public int UnreadCount { get; set; } = 0;

        [Column("muted")]
        [Required]
        public bool Muted { get; set; } = false;

        [Column("lastMessage")]
        public string? LastMessage { get; set; }

        [Column("lastMessageAt")]
        public DateTime? LastMessageAt { get; set; }
    }
}