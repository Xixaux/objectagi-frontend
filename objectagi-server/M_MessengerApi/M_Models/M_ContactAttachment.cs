namespace M_Models
{
    public class M_ContactAttachment
    {
        public string M_Id { get; set; } = string.Empty;
        public string M_ContactId { get; set; } = string.Empty;
        public string M_Type { get; set; } = string.Empty;
        public string M_Value { get; set; } = string.Empty;
        public M_Contact? M_Contact { get; set; }
    }
}