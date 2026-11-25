
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using NexusERP_D2.Models.ViewModels;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SerializationController : Controller
    {
        private readonly IEmployeeRepository _repository;

        public SerializationController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _repository.GetAllAsync();

            ViewBag.Employees = employees;

            return View(new SerializationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Serialize(
            SerializationViewModel model)
        {
            var employee = await _repository.GetByIdAsync(model.EmployeeId);

            if (employee == null)
            {
                ModelState.AddModelError("", "Employee not found.");

                ViewBag.Employees = await _repository.GetAllAsync();
                return View("Index", model);
            }

            model.JsonData = JsonSerializer.Serialize(
                employee,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            ViewBag.Employees = await _repository.GetAllAsync();

            return View("Index", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deserialize(SerializationViewModel model)
        {
            try
            {
                model.DeserializedEmployee =
                    JsonSerializer.Deserialize<NexusERP_D2.Models.Employee>(
                        model.JsonData);

                if (model.DeserializedEmployee == null)
                {
                    ModelState.AddModelError(
                        "", "JSON did not contain a valid Employee object.");
                }
            }
            catch (JsonException)
            {
                ModelState.AddModelError(
                    "", "Invalid JSON. Please provide valid Employee JSON.");
            }

            ViewBag.Employees = await _repository.GetAllAsync();

            return View("Index", model);
        }
    }
}
