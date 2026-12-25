namespace M_Models
{
    public class M_ContactPhoneNumber
    {
        public string M_Id { get; set; } = string.Empty;
        public string M_ContactId { get; set; } = string.Empty;
        public string M_Country { get; set; } = string.Empty;
        public string M_PhoneNumber { get; set; } = string.Empty;
        public string? M_Label { get; set; }
        public M_Contact? M_Contact { get; set; }
    }
}