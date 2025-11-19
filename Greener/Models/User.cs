namespace Greener.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateOnly CreatedAt { get; set; }
        public UserRole Role { get; set; }
        public Organization Organization { get; set; }
        public int OrganizationId { get; set; }
    }
    public enum UserRole { 
        Admin = 0,
        Viewe = 1,
        Analyst = 2
    }
}
