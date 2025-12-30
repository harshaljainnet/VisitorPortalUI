namespace WebApplication4.Models
{
    public class Host
    {
        public int Id { get; set; }  // maps to AD User ID
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
}
