using HabitTracker.Data;
using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Services
{
    public class HabitException : Exception
    {
        public HabitException(string message) : base(message) { }
    }

    public class HabitService
    {
        private readonly AppDbContext db;

        public HabitService(AppDbContext db)
        {
            this.db = db;
        }

        public static int CurrentStreak(IEnumerable<DateTime> dates, DateTime today)
        {
            var set = dates.Select(d => d.Date).ToHashSet();
            var day = set.Contains(today) ? today : today.AddDays(-1);
            int streak = 0;
            while (set.Contains(day))
            {
                streak++;
                day = day.AddDays(-1);
            }
            return streak;
        }

        public static int BestStreak(IEnumerable<DateTime> dates)
        {
            var sorted = dates.Select(d => d.Date).Distinct().OrderBy(d => d).ToList();
            int best = 0, run = 0;
            for (int i = 0; i < sorted.Count; i++)
            {
                run = i > 0 && sorted[i] == sorted[i - 1].AddDays(1) ? run + 1 : 1;
                best = Math.Max(best, run);
            }
            return best;
        }

        public static int Rate30(IEnumerable<DateTime> dates, DateTime startDate, DateTime today)
        {
            var from = startDate.Date > today.AddDays(-29) ? startDate.Date : today.AddDays(-29);
            var days = (today - from).Days + 1;
            if (days <= 0) return 0;
            var done = dates.Count(d => d.Date >= from && d.Date <= today);
            return (int)Math.Round(100.0 * done / days);
        }

        public async Task<int> BalanceAsync(int userId)
        {
            var earned = await db.CheckIns.Where(c => c.Habit!.UserId == userId).SumAsync(c => c.Points);
            var spent = await db.Redemptions.Where(r => r.UserId == userId).SumAsync(r => r.Cost);
            return earned - spent;
        }

        public async Task<Habit> OwnHabitAsync(int userId, int habitId)
        {
            return await db.Habits.Include(h => h.CheckIns).FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId)
                ?? throw new KeyNotFoundException();
        }

        public async Task CheckInAsync(int userId, int habitId, DateTime date)
        {
            var habit = await OwnHabitAsync(userId, habitId);
            var day = date.Date;
            var today = DateTime.Today;
            if (habit.IsArchived)
                throw new HabitException("This habit is archived");
            if (day > today)
                throw new HabitException("You can't check in for a future day");
            if (day < today.AddDays(-1))
                throw new HabitException("You can check in only for today or yesterday");
            if (day < habit.StartDate.Date)
                throw new HabitException("This day is before the habit started");
            if (habit.CheckIns.Any(c => c.Date.Date == day))
                throw new HabitException("Already checked in for this day");

            db.CheckIns.Add(new CheckIn { HabitId = habit.Id, Date = day, Points = habit.Points });
            await db.SaveChangesAsync();
        }

        public async Task UndoAsync(int userId, int habitId, DateTime date)
        {
            var habit = await OwnHabitAsync(userId, habitId);
            var day = date.Date;
            if (day < DateTime.Today.AddDays(-1))
                throw new HabitException("Only today's or yesterday's check-in can be removed");
            var checkIn = habit.CheckIns.FirstOrDefault(c => c.Date.Date == day)
                ?? throw new HabitException("There is no check-in on this day");
            if (await BalanceAsync(userId) - checkIn.Points < 0)
                throw new HabitException("These points were already spent on a reward");
            db.CheckIns.Remove(checkIn);
            await db.SaveChangesAsync();
        }

        public async Task<Redemption> RedeemAsync(int userId, int rewardId)
        {
            var reward = await db.Rewards.FirstOrDefaultAsync(r => r.Id == rewardId && r.UserId == userId)
                ?? throw new KeyNotFoundException();
            var balance = await BalanceAsync(userId);
            if (balance < reward.Cost)
                throw new HabitException($"You need {reward.Cost - balance} more points for {reward.Name}");
            var redemption = new Redemption { UserId = userId, RewardName = reward.Name, Cost = reward.Cost };
            db.Redemptions.Add(redemption);
            await db.SaveChangesAsync();
            return redemption;
        }
    }
}
