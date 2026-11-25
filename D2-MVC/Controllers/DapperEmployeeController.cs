using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DapperEmployeeController : Controller
    {
        private readonly IDapperEmployeeRepository _repository;

        public DapperEmployeeController(
            IDapperEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _repository.GetAllAsync();
            return View(employees);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }
    }
}