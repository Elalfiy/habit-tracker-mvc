using HabitTracker.Data;
using HabitTracker.Models;
using HabitTracker.Services;
using HabitTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Controllers
{
    [Authorize]
    public class RewardsController : BaseController
    {
        private readonly AppDbContext db;
        private readonly HabitService habits;

        public RewardsController(AppDbContext db, HabitService habits)
        {
            this.db = db;
            this.habits = habits;
        }

        public async Task<IActionResult> Index() => View(await Build(new RewardFormViewModel()));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "Form")] RewardFormViewModel form)
        {
            var name = form.Name?.Trim() ?? string.Empty;
            if (await db.Rewards.AnyAsync(r => r.UserId == UserId && r.Name == name))
                ModelState.AddModelError("Form.Name", "You already have this reward");
            if (!ModelState.IsValid)
                return View(nameof(Index), await Build(form));
            db.Rewards.Add(new Reward { Name = name, Cost = form.Cost, UserId = UserId });
            await db.SaveChangesAsync();
            Success($"Reward \"{name}\" added");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Redeem(int id)
        {
            try
            {
                var r = await habits.RedeemAsync(UserId, id);
                Success($"Enjoy your {r.RewardName}!");
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (HabitException ex)
            {
                Error(ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reward = await db.Rewards.FirstOrDefaultAsync(r => r.Id == id && r.UserId == UserId);
            if (reward == null)
                return NotFound();
            db.Rewards.Remove(reward);
            await db.SaveChangesAsync();
            Success("Reward removed");
            return RedirectToAction(nameof(Index));
        }

        private async Task<RewardsViewModel> Build(RewardFormViewModel form)
        {
            var rewards = await db.Rewards.Where(r => r.UserId == UserId).OrderBy(r => r.Cost).ToListAsync();
            var history = await db.Redemptions.Where(r => r.UserId == UserId).OrderByDescending(r => r.RedeemedAt).Take(20).ToListAsync();
            return new RewardsViewModel
            {
                Balance = await habits.BalanceAsync(UserId),
                Rewards = rewards.Select(r => (r.Id, r.Name, r.Cost)).ToList(),
                History = history.Select(h => (h.RewardName, h.Cost, h.RedeemedAt)).ToList(),
                Form = form
            };
        }
    }
}
