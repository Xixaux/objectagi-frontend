// File: M_Models/M_Dtos/M_ContactDto.cs
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace M_Models.M_Dtos
{
    public class M_ContactDto
    {
        [JsonPropertyName("id")]
        public string M_Id { get; set; } = string.Empty;

        [JsonPropertyName("userId")]
        public string? UserId { get; set; }

        [JsonPropertyName("avatar")]
        public string? M_Avatar { get; set; }

        [JsonPropertyName("name")]
        public string M_Name { get; set; } = string.Empty;

        [JsonPropertyName("about")]
        public string M_About { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string M_Status { get; set; } = "offline";

        [JsonPropertyName("details")]
        public M_ContactDetailsDto M_Details { get; set; } = new();

        [JsonPropertyName("attachments")]
        public M_ContactAttachmentsDto M_Attachments { get; set; } = new();
    }

    public class M_ContactDetailsDto
    {
        [JsonPropertyName("emails")]
        public List<M_ContactEmailDto> M_Emails { get; set; } = new();

        [JsonPropertyName("phoneNumbers")]
        public List<M_ContactPhoneNumberDto> M_PhoneNumbers { get; set; } = new();

        [JsonPropertyName("title")]
        public string? M_Title { get; set; }

        [JsonPropertyName("company")]
        public string M_Company { get; set; } = string.Empty;

        [JsonPropertyName("birthday")]
        public string M_Birthday { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string M_Address { get; set; } = string.Empty;
    }

    public class M_ContactEmailDto
    {
        [JsonPropertyName("email")]
        public string M_Email { get; set; } = string.Empty;

        [JsonPropertyName("label")]
        public string M_Label { get; set; } = string.Empty;
    }

    public class M_ContactPhoneNumberDto
    {
        [JsonPropertyName("country")]
        public string M_Country { get; set; } = string.Empty;

        [JsonPropertyName("phoneNumber")]
        public string M_PhoneNumber { get; set; } = string.Empty;

        [JsonPropertyName("label")]
        public string M_Label { get; set; } = string.Empty;
    }

    public class M_ContactAttachmentsDto
    {
        [JsonPropertyName("media")]
        public List<string> M_Media { get; set; } = new();

        [JsonPropertyName("docs")]
        public List<string> M_Docs { get; set; } = new();

        [JsonPropertyName("links")]
        public List<string> M_Links { get; set; } = new();
    }
}