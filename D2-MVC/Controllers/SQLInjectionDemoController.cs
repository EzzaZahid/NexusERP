
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SQLInjectionDemoController : Controller
    {
        private readonly SQLInjectionDemoRepository _repository;

        public SQLInjectionDemoController(
            SQLInjectionDemoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Search(string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                TempData["Error"] = "Enter a name to search.";
                return RedirectToAction(nameof(Index));
            }

            if (searchTerm.Length > 100)
            {
                TempData["Error"] = "Search term cannot exceed 100 characters.";
                return RedirectToAction(nameof(Index));
            }

            var employees = await _repository.SearchEmployeesAsync(searchTerm);

            ViewBag.SearchTerm = searchTerm;
            ViewBag.ResultCount = employees.Count;

            return View("Index", employees);
        }
    }
}
