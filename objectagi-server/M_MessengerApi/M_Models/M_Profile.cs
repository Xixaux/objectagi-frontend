namespace M_Models
{
    public class M_Profile
    {
        public string M_Id { get; set; } = string.Empty;
        public string M_Name { get; set; } = string.Empty;
        public string M_Email { get; set; } = string.Empty;
        public string? M_Status { get; set; }
        public string? M_Avatar { get; set; }
        public string? M_About { get; set; }
    }
}