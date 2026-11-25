
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NexusERP_D2.Models;
using NexusERP_D2.Models.ViewModels;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProjectController : Controller
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IEmployeeRepository _employeeRepository;

        private static readonly string[] ValidStatuses =
        {
            "Planning",
            "Active",
            "On Hold",
            "Completed"
        };

        public ProjectController(
            IProjectRepository projectRepository,
            IClientRepository clientRepository,
            IEmployeeRepository employeeRepository)
        {
            _projectRepository = projectRepository;
            _clientRepository = clientRepository;
            _employeeRepository = employeeRepository;
        }

        // GET: /Project
        public async Task<IActionResult> Index(string? search)
        {
            ViewBag.Search = search;

            var projects =
                await _projectRepository.GetAllAsync(search);

            return View(projects);
        }

        // GET: /Project/Create
        public async Task<IActionResult> Create()
        {
            var model = new ProjectViewModel();

            await LoadDropdownsAsync(
                model.ClientId,
                model.ManagerId,
                model.Status);

            return View(model);
        }

        // POST: /Project/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ProjectViewModel model)
        {
            ValidateProject(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    model.ClientId,
                    model.ManagerId,
                    model.Status);

                return View(model);
            }

            var client =
                await _clientRepository.GetByIdAsync(model.ClientId);

            var manager =
                await _employeeRepository.GetByIdAsync(model.ManagerId);

            if (client == null || manager == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please select an existing client and employee.");

                await LoadDropdownsAsync(
                    model.ClientId,
                    model.ManagerId,
                    model.Status);

                return View(model);
            }

            var project = new Project
            {
                ProjectName = model.ProjectName,
                Description = model.Description,
                ClientId = model.ClientId,
                ManagerId = model.ManagerId,
                StartDate = model.StartDate,
                Deadline = model.Deadline,
                Status = model.Status
            };

            await _projectRepository.AddAsync(project);

            TempData["Success"] =
                "Project created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Project/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var project =
                await _projectRepository.GetByIdAsync(id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        // GET: /Project/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var project =
                await _projectRepository.GetByIdAsync(id);

            if (project == null)
                return NotFound();

            var model = new ProjectViewModel
            {
                Id = project.Id,
                ProjectName = project.ProjectName,
                Description = project.Description,
                ClientId = project.ClientId,
                ManagerId = project.ManagerId,
                StartDate = project.StartDate,
                Deadline = project.Deadline,
                Status = project.Status
            };

            await LoadDropdownsAsync(
                model.ClientId,
                model.ManagerId,
                model.Status);

            return View(model);
        }

        // POST: /Project/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ProjectViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            ValidateProject(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    model.ClientId,
                    model.ManagerId,
                    model.Status);

                return View(model);
            }

            var project =
                await _projectRepository.GetByIdAsync(id);

            if (project == null)
                return NotFound();

            var client =
                await _clientRepository.GetByIdAsync(model.ClientId);

            var manager =
                await _employeeRepository.GetByIdAsync(model.ManagerId);

            if (client == null || manager == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please select an existing client and employee.");

                await LoadDropdownsAsync(
                    model.ClientId,
                    model.ManagerId,
                    model.Status);

                return View(model);
            }

            project.ProjectName = model.ProjectName;
            project.Description = model.Description;
            project.ClientId = model.ClientId;
            project.ManagerId = model.ManagerId;
            project.StartDate = model.StartDate;
            project.Deadline = model.Deadline;
            project.Status = model.Status;

            await _projectRepository.UpdateAsync(project);

            TempData["Success"] =
                "Project updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Project/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var project =
                await _projectRepository.GetByIdAsync(id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        // POST: /Project/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project =
                await _projectRepository.GetByIdAsync(id);

            if (project == null)
                return NotFound();

            await _projectRepository.DeleteAsync(project);

            TempData["Success"] =
                "Project deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Load actual Clients, Employees and valid statuses
        private async Task LoadDropdownsAsync(
            int? selectedClientId = null,
            int? selectedManagerId = null,
            string? selectedStatus = null)
        {
            var clients =
                await _clientRepository.GetAllAsync();

            var employees =
                await _employeeRepository.GetAllAsync();

            ViewBag.Clients = new SelectList(
                clients,
                "Id",
                "Name",
                selectedClientId);

            ViewBag.Managers = new SelectList(
                employees,
                "Id",
                "FullName",
                selectedManagerId);

            ViewBag.Statuses = new SelectList(
                ValidStatuses,
                selectedStatus);
        }

        // Server-side validation
        private void ValidateProject(ProjectViewModel model)
        {
            if (model.StartDate == default)
            {
                ModelState.AddModelError(
                    nameof(model.StartDate),
                    "Start date is required.");
            }

            if (model.Deadline == default)
            {
                ModelState.AddModelError(
                    nameof(model.Deadline),
                    "Deadline is required.");
            }
            else if (
                model.StartDate != default &&
                model.Deadline < model.StartDate)
            {
                ModelState.AddModelError(
                    nameof(model.Deadline),
                    "Deadline cannot be earlier than the start date.");
            }

            if (!ValidStatuses.Contains(model.Status))
            {
                ModelState.AddModelError(
                    nameof(model.Status),
                    "Select a valid project status.");
            }
        }
    }
}
