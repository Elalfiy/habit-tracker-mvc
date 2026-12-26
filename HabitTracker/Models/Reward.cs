namespace HabitTracker.Models
{
    public class Reward
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Cost { get; set; }
        public int UserId { get; set; }
        public AppUser? User { get; set; }
    }
}
