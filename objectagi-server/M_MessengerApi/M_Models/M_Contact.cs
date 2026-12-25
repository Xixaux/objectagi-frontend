namespace M_Models
{
    public class M_Contact
    {
        public string M_Id { get; set; } = string.Empty;
        public string? M_Avatar { get; set; }
        public string M_Name { get; set; } = string.Empty;
        public string? M_About { get; set; }
        public string? M_Status { get; set; }
        public string? M_Title { get; set; }
        public string? M_Company { get; set; }
        public DateTime? M_Birthday { get; set; }
        public string? M_Address { get; set; }
        public bool M_IsSystem { get; set; } = false;

        // --- NEW PRIVACY & OWNERSHIP FIELDS ---
        public bool M_IsPublic { get; set; } = false;
        public string? M_UserId { get; set; }

        public List<M_ContactEmail> M_Emails { get; set; } = new();
        public List<M_ContactPhoneNumber> M_PhoneNumbers { get; set; } = new();
        public List<M_ContactAttachment> M_Attachments { get; set; } = new();
        public List<M_ChatContact> M_ChatContacts { get; set; } = new();
        public List<M_Message> M_Messages { get; set; } = new();
    }
}