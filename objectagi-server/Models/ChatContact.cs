using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("chat_contacts")]
    public class ChatContact
    {
        [Key]
        [Column("chatId")]
        public Guid ChatId { get; set; }

        [Key]
        [Column("contactId")]
        public Guid ContactId { get; set; }
    }
}