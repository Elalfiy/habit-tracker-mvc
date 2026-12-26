namespace HabitTracker.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Habit> Habits { get; set; } = new List<Habit>();
        public ICollection<Reward> Rewards { get; set; } = new List<Reward>();
    }
}
