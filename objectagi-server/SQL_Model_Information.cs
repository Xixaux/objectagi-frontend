namespace FrontEndObjectAGI.Server
{
    public class Information
    {
        public int Id { get; set; } // Changed to int for auto-incrementing primary key
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public bool TwoStepVerification { get; set; }
        public bool AskPasswordChange { get; set; }
    }
}