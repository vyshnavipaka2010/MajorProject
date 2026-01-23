namespace XRayDiagnosticSystem.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? ContactNumber { get; set; }
        public string Role { get; set; } = "Patient";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
