using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.Controllers
{
    public class BaseController : Controller
    {
        protected int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        protected void Success(string message) => TempData["Success"] = message;

        protected void Error(string message) => TempData["Error"] = message;
    }
}
