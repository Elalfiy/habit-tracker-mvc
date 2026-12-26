# Case Study: Habit Tracker

## The problem

People start new habits (reading, sport, studying) and stop after a few days. A paper list doesn't show how many days in a row
they kept going, and there is nothing that rewards them for it.

## The solution

A web app where every check-in gives points and keeps a streak alive, and the points can be spent on rewards the user picks himself.

## Main entities

- **User**: name, email and hashed password
- **Category**: Health, Study, Work, Personal (each with its color)
- **Habit**: name, description, category, points per day, start date and if it is archived
- **CheckIn**: one habit done on one day, with the points it gave
- **Reward**: something the user wants and its cost in points
- **Redemption**: a reward that was taken, its cost and when

## Rules

1. A habit can be checked in once per day.
2. Check-ins are allowed only for today or yesterday, never for the future and never before the habit started.
3. An archived habit can't be checked in and doesn't show on the today page.
4. The current streak counts the days in a row up to today, or up to yesterday if today is not done yet.
5. The last 30 days rate counts only the days since the habit started.
6. Points to spend = points of all check-ins - points of all rewards taken.
7. A reward can be taken only with enough points, and a check-in can't be undone if its points were already spent.
8. A habit's start date can't move after its first check-in, and two active habits can't have the same name.
9. A user can't open, check in or redeem anything that belongs to another user.

## Tested

The rules above are covered by tests that log in, post the real forms and read the pages: login, register, check-in,
yesterday, undo, streaks, validation, archive, rewards, points balance and other users' data (57 checks).
