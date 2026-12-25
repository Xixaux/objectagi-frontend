using System.Text.Json.Serialization;

namespace M_Models.M_Dtos
{
    public class M_ChatDto
    {
        [JsonPropertyName("id")]
        public string M_Id { get; set; } = string.Empty;

        [JsonPropertyName("contactIds")]
        public List<string> M_ContactIds { get; set; } = [];

        [JsonPropertyName("unreadCount")]
        public int M_UnreadCount { get; set; }

        [JsonPropertyName("muted")]
        public bool M_Muted { get; set; }

        [JsonPropertyName("lastMessage")]
        public string M_LastMessage { get; set; } = string.Empty;

        [JsonPropertyName("lastMessageAt")]
        public string M_LastMessageAt { get; set; } = string.Empty;
    }
}