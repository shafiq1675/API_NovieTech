using NovieTech.API.Infrastructure.Models.Auth;
using NovieTech.API.Infrastructure.Models.HRM;
using NovieTech.API.Infrastructure.Models.Inventory;

namespace NovieTech.API.Infrastructure.Models.Common
{
    public class Branch : BaseEntity
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<User> Users { get; set; } = new List<User>();
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public virtual ICollection<Stock> Stock { get; set; } = new List<Stock>();
    }
}
