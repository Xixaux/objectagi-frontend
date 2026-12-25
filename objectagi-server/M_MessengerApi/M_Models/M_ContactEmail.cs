namespace M_Models
{
    public class M_ContactEmail
    {
        public string M_Id { get; set; } = string.Empty;
        public string M_ContactId { get; set; } = string.Empty;
        public string M_Email { get; set; } = string.Empty;
        public string? M_Label { get; set; }
        public M_Contact? M_Contact { get; set; }
    }
}