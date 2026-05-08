namespace NovieTech.API.Infrastructure.Models.Auth
{
    public class Permission : Common.BaseEntity
    {
        public string PermissionName { get; set; }
        public string PermissionCode { get; set; }
        public string PermissionType { get; set; } // Module (Sales, HRM, etc.)
        public string Description { get; set; }

        // Navigation properties
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
