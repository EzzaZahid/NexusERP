
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ADOConnectedController : Controller
    {
        private readonly ADOConnectedRepository _repository;

        public ADOConnectedController(
            ADOConnectedRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees =
                await _repository.GetAllEmployeesAsync();

            ViewBag.EmployeeCount =
                await _repository.GetEmployeeCountAsync();

            return View(employees);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            string newStatus)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(newStatus))
            {
                TempData["Error"] = "Invalid employee ID or status.";
                return RedirectToAction(nameof(Index));
            }

            int rowsAffected =
                await _repository.UpdateEmployeeStatusAsync(
                    id, newStatus.Trim());

            if (rowsAffected > 0)
                TempData["Success"] = "Employee status updated successfully.";
            else
                TempData["Error"] = "Employee was not found or no update was made.";

            return RedirectToAction(nameof(Index));
        }
    }
}
