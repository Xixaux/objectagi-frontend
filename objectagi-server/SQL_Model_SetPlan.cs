namespace FrontEndObjectAGI.Server
{
    public class SetPlan
    {
        public int Id { get; set; } // Changed to int for auto-incrementing primary key
        public string Plan { get; set; } = string.Empty;
        public string CardHolder { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string CardExpiration { get; set; } = string.Empty;
        public string CardCVC { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
    }
}