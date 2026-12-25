namespace FrontEndObjectAGI.Server
{
    public class SetNotifications
    {
        public int Id { get; set; }
        public bool Communication { get; set; }
        public bool Security { get; set; }
        public bool Meetups { get; set; }
        public bool Comments { get; set; }
        public bool Mention { get; set; }
        public bool Follow { get; set; }
        public bool Inquiry { get; set; }
    }
}