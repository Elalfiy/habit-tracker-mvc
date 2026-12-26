using System.ComponentModel.DataAnnotations;

namespace HabitTracker.ViewModels
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterViewModel
    {
        [Required, StringLength(100, MinimumLength = 3), Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "The passwords don't match"), Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class HabitFormViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(80, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choose a category"), Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Range(1, 50), Display(Name = "Points per day")]
        public int Points { get; set; } = 10;

        [DataType(DataType.Date), Display(Name = "Start date")]
        public DateTime StartDate { get; set; } = DateTime.Today;
    }

    public class RewardFormViewModel
    {
        [Required, StringLength(80, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(10, 100000)]
        public int Cost { get; set; } = 100;
    }

    public class HabitCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Points { get; set; }
        public bool DoneToday { get; set; }
        public bool DoneYesterday { get; set; }
        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }
        public int Rate30 { get; set; }
        public int TotalCheckIns { get; set; }
        public bool IsArchived { get; set; }
        public DateTime StartDate { get; set; }
        public List<bool> LastSevenDays { get; set; } = new();
    }

    public class DayBarViewModel
    {
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }
        public int Percent { get; set; }
    }

    public class DashboardViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Balance { get; set; }
        public int DoneToday { get; set; }
        public int TotalHabits { get; set; }
        public int BestStreak { get; set; }
        public int PointsThisWeek { get; set; }
        public List<HabitCardViewModel> Habits { get; set; } = new();
        public List<DayBarViewModel> Week { get; set; } = new();
    }

    public class HabitDetailsViewModel
    {
        public HabitCardViewModel Habit { get; set; } = new();
        public List<(DateTime Day, bool Done)> Days { get; set; } = new();
    }

    public class RewardsViewModel
    {
        public int Balance { get; set; }
        public List<(int Id, string Name, int Cost)> Rewards { get; set; } = new();
        public List<(string Name, int Cost, DateTime At)> History { get; set; } = new();
        public RewardFormViewModel Form { get; set; } = new();
    }
}
