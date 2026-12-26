namespace HabitTracker.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = "#5b6c8f";
        public ICollection<Habit> Habits { get; set; } = new List<Habit>();
    }
}
