using HabitTracker.Data;
using HabitTracker.Models;
using HabitTracker.Services;
using HabitTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Controllers
{
    [Authorize]
    public class HabitsController : BaseController
    {
        private readonly AppDbContext db;
        private readonly HabitService habits;

        public HabitsController(AppDbContext db, HabitService habits)
        {
            this.db = db;
            this.habits = habits;
        }

        public async Task<IActionResult> Index(bool archived = false)
        {
            var today = DateTime.Today;
            var list = await db.Habits.Include(h => h.Category).Include(h => h.CheckIns)
                .Where(h => h.UserId == UserId && h.IsArchived == archived)
                .OrderBy(h => h.Name)
                .ToListAsync();
            ViewBag.Archived = archived;
            return View(list.Select(h => Cards.From(h, today)).ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var habit = await habits.OwnHabitAsync(UserId, id);
                await db.Entry(habit).Reference(h => h.Category).LoadAsync();
                var today = DateTime.Today;
                var dates = habit.CheckIns.Select(c => c.Date.Date).ToHashSet();
                var model = new HabitDetailsViewModel
                {
                    Habit = Cards.From(habit, today),
                    Days = Enumerable.Range(0, 28).Select(i => today.AddDays(i - 27)).Select(d => (d, dates.Contains(d))).ToList()
                };
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View(new HabitFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HabitFormViewModel model)
        {
            await Validate(model);
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(model);
            }
            db.Habits.Add(new Habit
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim() ?? string.Empty,
                CategoryId = model.CategoryId,
                Points = model.Points,
                StartDate = model.StartDate.Date,
                UserId = UserId
            });
            await db.SaveChangesAsync();
            Success($"Habit \"{model.Name.Trim()}\" added");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var habit = await db.Habits.FirstOrDefaultAsync(h => h.Id == id && h.UserId == UserId);
            if (habit == null)
                return NotFound();
            await LoadCategories();
            return View(new HabitFormViewModel
            {
                Id = habit.Id,
                Name = habit.Name,
                Description = habit.Description,
                CategoryId = habit.CategoryId,
                Points = habit.Points,
                StartDate = habit.StartDate
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HabitFormViewModel model)
        {
            var habit = await db.Habits.Include(h => h.CheckIns).FirstOrDefaultAsync(h => h.Id == id && h.UserId == UserId);
            if (habit == null)
                return NotFound();
            await Validate(model, id);
            if (habit.CheckIns.Any(c => c.Date.Date < model.StartDate.Date))
                ModelState.AddModelError(nameof(model.StartDate), "There are check-ins before this date");
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(model);
            }
            habit.Name = model.Name.Trim();
            habit.Description = model.Description?.Trim() ?? string.Empty;
            habit.CategoryId = model.CategoryId;
            habit.Points = model.Points;
            habit.StartDate = model.StartDate.Date;
            await db.SaveChangesAsync();
            Success("Habit updated");
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(int id, bool restore = false)
        {
            var habit = await db.Habits.FirstOrDefaultAsync(h => h.Id == id && h.UserId == UserId);
            if (habit == null)
                return NotFound();
            habit.IsArchived = !restore;
            await db.SaveChangesAsync();
            Success(restore ? $"\"{habit.Name}\" is back" : $"\"{habit.Name}\" archived");
            return RedirectToAction(nameof(Index), new { archived = restore });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Check(int id, bool yesterday = false, string? returnTo = null)
        {
            try
            {
                await habits.CheckInAsync(UserId, id, yesterday ? DateTime.Today.AddDays(-1) : DateTime.Today);
                Success("Nice! Points added");
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (HabitException ex)
            {
                Error(ex.Message);
            }
            return Back(returnTo, id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Undo(int id, bool yesterday = false, string? returnTo = null)
        {
            try
            {
                await habits.UndoAsync(UserId, id, yesterday ? DateTime.Today.AddDays(-1) : DateTime.Today);
                Success("Check-in removed");
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (HabitException ex)
            {
                Error(ex.Message);
            }
            return Back(returnTo, id);
        }

        private IActionResult Back(string? returnTo, int id) =>
            returnTo == "details" ? RedirectToAction(nameof(Details), new { id }) : RedirectToAction("Index", "Home");

        private async Task Validate(HabitFormViewModel model, int id = 0)
        {
            if (!await db.Categories.AnyAsync(c => c.Id == model.CategoryId))
                ModelState.AddModelError(nameof(model.CategoryId), "Choose a category");
            if (model.StartDate.Date > DateTime.Today.AddDays(30))
                ModelState.AddModelError(nameof(model.StartDate), "The start date can be at most 30 days from today");
            var name = model.Name?.Trim() ?? string.Empty;
            if (await db.Habits.AnyAsync(h => h.UserId == UserId && h.Name == name && h.Id != id && !h.IsArchived))
                ModelState.AddModelError(nameof(model.Name), "You already have a habit with this name");
        }

        private async Task LoadCategories()
        {
            ViewBag.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        }
    }
}
