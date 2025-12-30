namespace WebApplication4.Models
{
    public class VisitorSettings
    {
        // Notification
        public bool EnableEmail { get; set; }
        public bool EnableSMS { get; set; }
        public string NotifyEmail { get; set; } = "admin@example.com";
        public string NotifySMS { get; set; } = "+91-XXXXXXXXXX";

        // Limits & Rules
        public int MaxVisitors { get; set; } = 50;
        public List<string> AllowedTypes { get; set; } = new List<string> { "Client", "Vendor", "Contractor" };
        public string VisitHours { get; set; } = "09:00 AM - 06:00 PM";

        // Misc
        public string BadgeTemplate { get; set; } = "VIS";
        public int MaxVisitDuration { get; set; } = 4;
    }
}
