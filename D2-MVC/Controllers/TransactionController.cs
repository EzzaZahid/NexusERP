
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusERP_D2.Data;
using NexusERP_D2.Models.ViewModels;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TransactionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransactionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await LoadEmployeesAsync();

            return View(new TransactionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            TransactionViewModel model)
        {
            if (model.SelectedEmployeeIds == null ||
                model.SelectedEmployeeIds.Count == 0)
            {
                ModelState.AddModelError(
                    "",
                    "Please select at least one employee.");
            }

            if (string.IsNullOrWhiteSpace(model.NewStatus))
            {
                ModelState.AddModelError(
                    nameof(model.NewStatus),
                    "Please enter a status.");
            }

            if (!ModelState.IsValid)
            {
                await LoadEmployeesAsync();
                return View("Index", model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var employees = await _context.Employees
                    .Where(e => model.SelectedEmployeeIds.Contains(e.Id))
                    .ToListAsync();

                if (employees.Count != model.SelectedEmployeeIds.Distinct().Count())
                {
                    await transaction.RollbackAsync();

                    ModelState.AddModelError(
                        "",
                        "One or more selected employees could not be found.");

                    await LoadEmployeesAsync();
                    return View("Index", model);
                }

                foreach (var employee in employees)
                {
                    employee.EmploymentStatus = model.NewStatus.Trim();
                }

                // Save changes inside the transaction.
                await _context.SaveChangesAsync();

                if (model.SimulateRollback)
                {
                    // Undo the changes for demonstration.
                    await transaction.RollbackAsync();

                    TempData["Success"] =
                        "ROLLBACK successful: database changes were undone.";
                }
                else
                {
                    // Permanently commit the changes.
                    await transaction.CommitAsync();

                    TempData["Success"] =
                        "COMMIT successful: employee statuses updated.";
                }
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Transaction failed. All changes were rolled back.";
            }

            await LoadEmployeesAsync();

            return View("Index", new TransactionViewModel());
        }

        private async Task LoadEmployeesAsync()
        {
            ViewBag.Employees = await _context.Employees
                .AsNoTracking()
                .OrderBy(e => e.FullName)
                .ToListAsync();
        }
    }
}
