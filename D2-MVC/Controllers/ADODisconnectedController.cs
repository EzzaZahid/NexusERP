
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusERP_D2.Repositories;
using System.Data;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ADODisconnectedController : Controller
    {
        private readonly ADODisconnectedRepository _repository;

        public ADODisconnectedController(
            ADODisconnectedRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            DataSet dataSet = _repository.GetEmployees();

            DataTable employees = dataSet.Tables["Employees"]
                ?? new DataTable("Employees");

            return View(employees);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(
            int id,
            string newStatus)
        {
            string[] allowedStatuses =
            {
                "Active",
                "Inactive",
                "On Leave"
            };

            if (id <= 0 ||
                !allowedStatuses.Contains(newStatus))
            {
                TempData["Error"] = "Invalid employee ID or status.";
                return RedirectToAction(nameof(Index));
            }

            int rowsAffected =
                _repository.UpdateEmployeeStatus(id, newStatus);

            if (rowsAffected > 0)
            {
                TempData["Success"] =
                    "Employee updated using ADO.NET Disconnected Architecture.";
            }
            else
            {
                TempData["Error"] = "Employee record not found.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
