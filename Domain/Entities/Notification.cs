namespace Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Message { get; set; } = null!;
        public DateTime NotifyTime { get; set; }
        public string NotificationType { get; set; } = "Reminder";
        public bool IsSent { get; set; } = false;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation
        public User? User { get; set; }
    }
}
