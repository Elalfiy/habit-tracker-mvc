namespace HabitTracker.Models
{
    public class Redemption
    {
        public int Id { get; set; }
        public string RewardName { get; set; } = string.Empty;
        public int Cost { get; set; }
        public DateTime RedeemedAt { get; set; } = DateTime.Now;
        public int UserId { get; set; }
        public AppUser? User { get; set; }
    }
}
