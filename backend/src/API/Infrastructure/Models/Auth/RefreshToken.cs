namespace NovieTech.API.Infrastructure.Models.Auth
{
    public class RefreshToken : Common.BaseEntity
    {
        public int UserId { get; set; }
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked { get; set; } = false;

        // Navigation properties
        public virtual User User { get; set; }
    }
}
