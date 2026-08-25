using FitLog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FitLog.Controllers
{
    [Authorize]
    public class DailyLogsController : Controller
    {
        private readonly FoodContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DailyLogsController(FoodContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: DailyLogs
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var logs = await _context.DailyLogs
                .Include(d => d.FoodItem)
                .Where(d => d.UserId == user.Id && d.Date >= today && d.Date < tomorrow)
                .ToListAsync();

            return View(logs);
        }

        public IActionResult Create()
        {
            ViewBag.FoodItems = new SelectList(_context.FoodItems.OrderBy(f => f.Name), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FoodItemId,QuantityInGrams")] DailyLog dailyLog)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            dailyLog.UserId = user.Id;
            dailyLog.Date = DateTime.Today;

            // تجاهل الخصائص دي عشان الفورم ميضربش Error
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("FoodItem"); // السطر ده كان ناقص

            if (ModelState.IsValid)
            {
                _context.Add(dailyLog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.FoodItems = new SelectList(_context.FoodItems.OrderBy(f => f.Name), "Id", "Name", dailyLog.FoodItemId);
            return View(dailyLog);
        }

        // POST: DailyLogs/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var dailyLog = await _context.DailyLogs.FirstOrDefaultAsync(d => d.Id == id && d.UserId == user.Id);

            if (dailyLog != null)
            {
                _context.DailyLogs.Remove(dailyLog);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}