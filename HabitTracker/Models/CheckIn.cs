namespace HabitTracker.Models
{
    public class CheckIn
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int Points { get; set; }
        public int HabitId { get; set; }
        public Habit? Habit { get; set; }
    }
}
