namespace HabitTracker.Models
{
    public class Habit
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Today;
        public int Points { get; set; } = 10;
        public bool IsArchived { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int UserId { get; set; }
        public AppUser? User { get; set; }
        public ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
    }
}
