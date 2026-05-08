namespace NovieTech.API.Infrastructure.Models.Auth
{
    public class User : Common.BaseEntity
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int BranchId { get; set; }
        public int? EmployeeId { get; set; }
        public string Status { get; set; } = "Active"; // Active, Inactive, Suspended
        public DateTime? LastLoginAt { get; set; }

        // Navigation properties
        public virtual Common.Branch Branch { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
