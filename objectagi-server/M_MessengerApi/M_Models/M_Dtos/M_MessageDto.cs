using System.Text.Json.Serialization;

namespace M_Models.M_Dtos
{
    public class M_MessageDto
    {
        [JsonPropertyName("id")]
        public string M_Id { get; set; } = string.Empty;

        [JsonPropertyName("chatId")]
        public string M_ChatId { get; set; } = string.Empty;

        [JsonPropertyName("contactId")]
        public string M_ContactId { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public string M_Value { get; set; } = string.Empty;

        [JsonPropertyName("createdAt")]
        public string M_CreatedAt { get; set; } = string.Empty;
    }
}