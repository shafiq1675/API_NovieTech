namespace NovieTech.API.Infrastructure.Models.Auth
{
    public class Role : Common.BaseEntity
    {
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string RoleType { get; set; } = "System"; // System or Custom
        public string Description { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
