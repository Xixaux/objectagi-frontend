namespace FrontEndObjectAGI.Server
{
    public class MessengerContact
    {
        public string Id { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public string? Background { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; } // Added
        public string? About { get; set; }
        public string? Status { get; set; }
        public string? CountryId { get; set; }
        public Country? Country { get; set; }
        public List<ContactEmail> Emails { get; set; } = [];
        public List<ContactPhoneNumber> PhoneNumbers { get; set; } = [];
        public List<ContactTag> ContactTags { get; set; } = [];
        public string? Title { get; set; }
        public string? Company { get; set; }
        public DateTime? Birthday { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
    }

    public class Country
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Iso { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? FlagImagePos { get; set; }
    }

    public class ContactEmail
    {
        public string Id { get; set; } = string.Empty;
        public string ContactId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Label { get; set; }
    }

    public class ContactPhoneNumber
    {
        public string Id { get; set; } = string.Empty;
        public string ContactId { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Label { get; set; }
    }

    public class Tag
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
    }

    public class ContactTag
    {
        public string ContactId { get; set; } = string.Empty;
        public string TagId { get; set; } = string.Empty;
        public MessengerContact? Contact { get; set; }
        public Tag? Tag { get; set; }
    }
}