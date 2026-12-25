using System.Text.Json.Serialization;

namespace M_Models.M_Dtos
{
    public class M_ProfileDto
    {
        [JsonPropertyName("id")]
        public string M_Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string M_Name { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string M_Email { get; set; } = string.Empty;

        [JsonPropertyName("avatar")]
        public string? M_Avatar { get; set; }

        [JsonPropertyName("about")]
        public string M_About { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string M_Status { get; set; } = string.Empty;
    }
}