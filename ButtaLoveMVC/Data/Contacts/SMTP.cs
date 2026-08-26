namespace ButtaLoveMVC.Data.Contacts
{
    public class SMTP
    {
        public int Port { get; set; }
        public string? SenderName { get; set; }
        public string? SenderEmail { get; set; }
        public string? Server { get; set; }
        public string? GoogleAppPassword { get; set; }
    }
}
