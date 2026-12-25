using FrontEndObjectAGI.Server.Models;

namespace M_Models
{
    public class M_Chat
    {
        public string M_Id { get; set; } = string.Empty;
        public int M_UnreadCount { get; set; }
        public bool M_Muted { get; set; }
        public string? M_LastMessage { get; set; }
        public DateTime? M_LastMessageAt { get; set; }
        public List<M_ChatContact> M_ChatContacts { get; set; } = new();
        public List<M_Message> M_Messages { get; set; } = new();
    }
}