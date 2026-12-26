using HabitTracker.Models;
using HabitTracker.ViewModels;

namespace HabitTracker.Services
{
    public static class Cards
    {
        public static HabitCardViewModel From(Habit h, DateTime today)
        {
            var dates = h.CheckIns.Select(c => c.Date.Date).ToList();
            return new HabitCardViewModel
            {
                Id = h.Id,
                Name = h.Name,
                Description = h.Description,
                Category = h.Category?.Name ?? string.Empty,
                Color = h.Category?.Color ?? "#5b6c8f",
                Points = h.Points,
                DoneToday = dates.Contains(today),
                DoneYesterday = dates.Contains(today.AddDays(-1)),
                CurrentStreak = HabitService.CurrentStreak(dates, today),
                BestStreak = HabitService.BestStreak(dates),
                Rate30 = HabitService.Rate30(dates, h.StartDate, today),
                TotalCheckIns = dates.Count,
                IsArchived = h.IsArchived,
                StartDate = h.StartDate,
                LastSevenDays = Enumerable.Range(0, 7).Select(i => dates.Contains(today.AddDays(i - 6))).ToList()
            };
        }
    }
}
