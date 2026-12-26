using HabitTracker.Models;

namespace HabitTracker.Data
{
    public static class SeedData
    {
        public static void Add(AppDbContext db)
        {
            if (!db.Categories.Any())
            {
                db.Categories.AddRange(
                    new Category { Name = "Health", Color = "#4f8a6e" },
                    new Category { Name = "Study", Color = "#4a6fa5" },
                    new Category { Name = "Work", Color = "#8a6d3b" },
                    new Category { Name = "Personal", Color = "#7a5c8e" });
                db.SaveChanges();
            }

            if (db.Users.Any())
                return;

            var user = new AppUser
            {
                FullName = "Youssef Elalfy",
                Email = "youssefelalfiy1@gmail.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
            };
            db.Users.Add(user);

            var health = db.Categories.First(c => c.Name == "Health");
            var study = db.Categories.First(c => c.Name == "Study");
            var personal = db.Categories.First(c => c.Name == "Personal");
            var today = DateTime.Today;

            var reading = new Habit { Name = "Read 20 pages", Description = "Any book, before sleeping", Category = personal, User = user, Points = 10, StartDate = today.AddDays(-20) };
            var gym = new Habit { Name = "Workout 30 minutes", Description = "Gym or home training", Category = health, User = user, Points = 20, StartDate = today.AddDays(-20) };
            var water = new Habit { Name = "Drink 2 liters of water", Category = health, User = user, Points = 5, StartDate = today.AddDays(-20) };
            var code = new Habit { Name = "Solve 2 problems", Description = "C++ problem solving practice", Category = study, User = user, Points = 15, StartDate = today.AddDays(-20) };
            db.Habits.AddRange(reading, gym, water, code);

            for (int d = 1; d <= 6; d++) db.CheckIns.Add(new CheckIn { Habit = reading, Date = today.AddDays(-d), Points = reading.Points });
            for (int d = 0; d <= 14; d += 2) db.CheckIns.Add(new CheckIn { Habit = gym, Date = today.AddDays(-d), Points = gym.Points });
            for (int d = 0; d <= 3; d++) db.CheckIns.Add(new CheckIn { Habit = water, Date = today.AddDays(-d), Points = water.Points });
            for (int d = 9; d <= 16; d++) db.CheckIns.Add(new CheckIn { Habit = code, Date = today.AddDays(-d), Points = code.Points });

            db.Rewards.AddRange(
                new Reward { Name = "Coffee outside", Cost = 60, User = user },
                new Reward { Name = "Movie night", Cost = 200, User = user },
                new Reward { Name = "New book", Cost = 400, User = user });

            db.Redemptions.Add(new Redemption { RewardName = "Coffee outside", Cost = 60, User = user, RedeemedAt = today.AddDays(-5).AddHours(18) });

            db.SaveChanges();
        }
    }
}
