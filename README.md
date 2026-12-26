# Habit Tracker

ASP.NET Core MVC web app to build daily habits: check in every day, keep streaks, earn points and spend them on rewards you choose.

**Built with:** C#, ASP.NET Core 8 MVC, Entity Framework Core, SQL Server, cookie authentication, Bootstrap

## What it does

- Register and log in (passwords are hashed with BCrypt). Every user sees only his own habits and rewards
- **Today page:** progress of the day, points to spend, points this week, the longest running streak,
  every habit with a check-in button and its last 7 days, and a chart of the last 7 days
- Check in for today, or for yesterday if you forgot, and undo it
- Every habit has a category, points per day and a start date
- **Habit page:** current streak, best streak, completion in the last 30 days, points earned and a 4 weeks calendar
- Archive habits you stopped and bring them back later
- **Rewards:** add your own rewards with a cost in points, redeem them when you have enough, and see the history

## How to run

1. Open `HabitTracker.sln` in Visual Studio and run it
2. On the first run it creates the database `HabitTrackerDb` on `(localdb)\MSSQLLocalDB` with categories and a demo account full of sample check-ins
3. The site opens on `http://localhost:5150`

You can also make the tables yourself with `database/create.sql`.

## Test account

| Email | Password |
|---|---|
| youssefelalfiy1@gmail.com | 123456 |

On the login page press **Use it** in the demo account box, then **Log in**.

The scenario and the rules are in [CASE_STUDY.md](CASE_STUDY.md).
