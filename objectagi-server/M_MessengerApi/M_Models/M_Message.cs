namespace M_Models
{
    public class M_Message
    {
        public string M_Id { get; set; } = string.Empty;
        public string M_ChatId { get; set; } = string.Empty;
        public string M_ContactId { get; set; } = string.Empty;
        public string M_Value { get; set; } = string.Empty;
        public DateTime M_CreatedAt { get; set; }
        public M_Chat? M_Chat { get; set; }
        public M_Contact? M_Contact { get; set; }
    }
}