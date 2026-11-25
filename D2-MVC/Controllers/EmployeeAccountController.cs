using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusERP_D2.Data;
using NexusERP_D2.Models;
using NexusERP_D2.Models.ViewModels;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeAccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeeAccountController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new EmployeeAccountLinkViewModel();

            await LoadDataAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Link(
            EmployeeAccountLinkViewModel model)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == model.SelectedEmployeeId);

            var user = await _userManager.FindByIdAsync(
                model.SelectedUserId);

            if (employee == null || user == null)
            {
                TempData["Error"] = "Invalid employee or user selected.";
                return RedirectToAction(nameof(Index));
            }

            if (!await _userManager.IsInRoleAsync(user, "Employee"))
            {
                TempData["Error"] =
                    "Only Identity users with the Employee role can be linked.";

                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrEmpty(employee.ApplicationUserId))
            {
                TempData["Error"] =
                    "This employee profile is already linked.";

                return RedirectToAction(nameof(Index));
            }

            bool userAlreadyLinked = await _context.Employees
                .AnyAsync(e => e.ApplicationUserId == user.Id);

            if (userAlreadyLinked)
            {
                TempData["Error"] =
                    "This Identity account is already linked to another employee.";

                return RedirectToAction(nameof(Index));
            }

            employee.ApplicationUserId = user.Id;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"{employee.FullName} successfully linked to {user.Email}.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDataAsync(
            EmployeeAccountLinkViewModel model)
        {
            var linkedUserIds = await _context.Employees
                .Where(e => e.ApplicationUserId != null)
                .Select(e => e.ApplicationUserId!)
                .ToListAsync();

            var employeeUsers =
                await _userManager.GetUsersInRoleAsync("Employee");

            model.UnlinkedEmployeeUsers = employeeUsers
                .Where(u => !linkedUserIds.Contains(u.Id))
                .OrderBy(u => u.FullName)
                .ToList();

            model.UnlinkedEmployees = await _context.Employees
                .Where(e => e.ApplicationUserId == null)
                .OrderBy(e => e.FullName)
                .ToListAsync();

            model.LinkedEmployees = await _context.Employees
                .Include(e => e.ApplicationUser)
                .AsNoTracking()
                .OrderBy(e => e.FullName)
                .ToListAsync();
        }
    }
}