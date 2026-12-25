namespace FrontEndObjectAGI.Server.Models
{
    public class UpdateConversationDto
    {
        public int UnreadCount { get; set; }
        public bool Muted { get; set; }
        public string LastMessage { get; set; }
        public DateTime? LastMessageAt { get; set; }
    }
}