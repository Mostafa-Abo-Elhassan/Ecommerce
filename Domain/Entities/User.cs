using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class User : IdentityUser
    {


        public string Role { get; set; } = "User";  // Rider, Driver, Company
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastLoginDate { get; set; }

        public ICollection<ActivityLog> ActivityLogs { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public ICollection<Order> Orders { get; set; }
        

        // إضافة الـ Refresh Tokens
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}

