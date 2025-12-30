namespace WebApplication4.Models
{
    public class VisitorRequest : Visitor
    {
        public int Id { get; set; }
        public string Host { get; set; }      // who the visitor is meeting
        public string Status { get; set; }    // Approved / Rejected / CheckedIn
        public string CheckInTime { get; set; }
        public string CheckOutTime { get; set; } // <-- Add this
    }
}
