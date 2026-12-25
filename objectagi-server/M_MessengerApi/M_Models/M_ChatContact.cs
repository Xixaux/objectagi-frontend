using System.ComponentModel.DataAnnotations.Schema; // 🎯 Ensure this using directive is added at the very top

namespace M_Models
{
    public class M_ChatContact
    {
        public string M_ChatId { get; set; } = string.Empty;
        public string M_ContactId { get; set; } = string.Empty;
        
        // 🎯 Maps the C# property context explicitly to your exact Postgres column casing
        [Column("userId")] 
        public string M_UserId { get; set; } = string.Empty; 
        
        public M_Chat? M_Chat { get; set; }
        public M_Contact? M_Contact { get; set; }
    }
}