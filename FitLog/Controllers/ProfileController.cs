using FitLog.Models;
using FitLog.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitLog.Controllers
{
    [Authorize]
    public class ProfileController:Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Setup()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

           
            var model = new ProfileSetupViewModel
            {
                Weight = user.Weight,
                Height = user.Height,
                Goal = user.Goal
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Setup(ProfileSetupViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

           
            double maintenanceCalories = model.Weight * 24 * 1.4;

            
            double targetCalories = model.Goal == FitnessGoal.Bulking
                ? maintenanceCalories + 500
                : maintenanceCalories - 500;

           
            double targetProtein = model.Weight * 2.2;
            double targetFats = model.Weight * 1.0;

            double proteinCalories = targetProtein * 4;
            double fatCalories = targetFats * 9;
            double remainingCalories = targetCalories - (proteinCalories + fatCalories);
            double targetCarbs = remainingCalories > 0 ? remainingCalories / 4 : 0;

            // 4. حفظ البيانات في حساب المستخدم
            user.Weight = model.Weight;
            user.Height = model.Height;
            user.Goal = model.Goal;
            user.TargetCalories = Math.Round(targetCalories, 0);
            user.TargetProtein = Math.Round(targetProtein, 1);
            user.TargetFats = Math.Round(targetFats, 1);
            user.TargetCarbs = Math.Round(targetCarbs, 1);

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}
