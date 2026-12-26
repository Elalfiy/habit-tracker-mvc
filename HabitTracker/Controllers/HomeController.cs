using HabitTracker.Data;
using HabitTracker.Services;
using HabitTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly AppDbContext db;
        private readonly HabitService habits;

        public HomeController(AppDbContext db, HabitService habits)
        {
            this.db = db;
            this.habits = habits;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var list = await db.Habits.Include(h => h.Category).Include(h => h.CheckIns)
                .Where(h => h.UserId == UserId && !h.IsArchived && h.StartDate <= today)
                .OrderBy(h => h.Name)
                .ToListAsync();
            var cards = list.Select(h => Cards.From(h, today)).OrderBy(c => c.DoneToday).ThenBy(c => c.Name).ToList();

            var weekStart = today.AddDays(-6);
            var weekChecks = list.SelectMany(h => h.CheckIns).Where(c => c.Date.Date >= weekStart).ToList();
            var week = Enumerable.Range(0, 7).Select(i =>
            {
                var day = weekStart.AddDays(i);
                var count = weekChecks.Count(c => c.Date.Date == day);
                return new DayBarViewModel
                {
                    Label = i == 6 ? "Today" : day.ToString("ddd"),
                    Count = count,
                    Percent = list.Count == 0 ? 0 : (int)Math.Round(100.0 * count / list.Count)
                };
            }).ToList();

            var model = new DashboardViewModel
            {
                Name = User.Identity!.Name!,
                Balance = await habits.BalanceAsync(UserId),
                DoneToday = cards.Count(c => c.DoneToday),
                TotalHabits = cards.Count,
                BestStreak = cards.Count == 0 ? 0 : cards.Max(c => c.CurrentStreak),
                PointsThisWeek = weekChecks.Sum(c => c.Points),
                Habits = cards,
                Week = week
            };
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Error() => View();
    }
}
