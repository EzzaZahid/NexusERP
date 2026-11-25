
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NexusERP_D2.Hubs;
using NexusERP_D2.Models;
using NexusERP_D2.Models.ViewModels;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TaskController : Controller
    {
        private readonly IProjectTaskRepository _taskRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHubContext<TaskHub> _hubContext;

        private static readonly string[] ValidPriorities =
            { "Low", "Medium", "High" };

        private static readonly string[] ValidStatuses =
            { "Pending", "In Progress", "On Hold", "Completed" };

        public TaskController(
            IProjectTaskRepository taskRepository,
            IProjectRepository projectRepository,
            IEmployeeRepository employeeRepository,
            IHubContext<TaskHub> hubContext)
        {
            _taskRepository = taskRepository;
            _projectRepository = projectRepository;
            _employeeRepository = employeeRepository;
            _hubContext = hubContext;
        }

        // GET: /Task
        public async Task<IActionResult> Index(int? projectId)
        {
            ViewBag.ProjectId = projectId;
            ViewBag.Projects = new SelectList(
                await _projectRepository.GetAllAsync(),
                "Id",
                "ProjectName",
                projectId);

            var tasks = await _taskRepository.GetAllAsync(projectId);
            return View(tasks);
        }

        // GET: /Task/Create
        public async Task<IActionResult> Create(int? projectId)
        {
            var model = new ProjectTaskViewModel
            {
                ProjectId = projectId ?? 0
            };

            await LoadDropdownsAsync(model);
            return View(model);
        }

        // POST: /Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectTaskViewModel model)
        {
            ValidateTask(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);
                return View(model);
            }

            var project = await _projectRepository.GetByIdAsync(model.ProjectId);
            var employee = await _employeeRepository.GetByIdAsync(model.AssignedEmployeeId);

            if (project == null || employee == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Select an existing project and employee.");

                await LoadDropdownsAsync(model);
                return View(model);
            }

            var task = new ProjectTask
            {
                ProjectId = model.ProjectId,
                Title = model.Title,
                Description = model.Description,
                AssignedEmployeeId = model.AssignedEmployeeId,
                Priority = model.Priority,
                Status = model.Status,
                DueDate = model.DueDate
            };

            await _taskRepository.AddAsync(task);
            //
            await _hubContext.Clients
   .Group($"task-employee-{task.AssignedEmployeeId}")
   .SendAsync("TaskAssigned", new
   {
       taskId = task.Id,
       title = task.Title,
       project = project.ProjectName,
       dueDate = task.DueDate.ToString("dd MMM yyyy")
   });


            TempData["Success"] = "Task created and assigned successfully.";

            return RedirectToAction(
                nameof(Index),
                new { projectId = model.ProjectId });
        }

        // GET: /Task/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            var model = new ProjectTaskViewModel
            {
                Id = task.Id,
                ProjectId = task.ProjectId,
                Title = task.Title,
                Description = task.Description,
                AssignedEmployeeId = task.AssignedEmployeeId,
                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate
            };

            await LoadDropdownsAsync(model);
            return View(model);
        }

        // POST: /Task/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ProjectTaskViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            ValidateTask(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);
                return View(model);
            }

            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            var project = await _projectRepository.GetByIdAsync(model.ProjectId);
            var employee = await _employeeRepository.GetByIdAsync(model.AssignedEmployeeId);

            if (project == null || employee == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Select an existing project and employee.");

                await LoadDropdownsAsync(model);
                return View(model);
            }

            task.ProjectId = model.ProjectId;
            task.Title = model.Title;
            task.Description = model.Description;
            task.AssignedEmployeeId = model.AssignedEmployeeId;
            task.Priority = model.Priority;
            task.Status = model.Status;
            task.DueDate = model.DueDate;

            await _taskRepository.UpdateAsync(task);
            //
            await _hubContext.Clients
    .Group("task-admins")
    .SendAsync("TaskStatusUpdated", new
    {
        taskId = task.Id,
        title = task.Title,
        status = task.Status,
        employee = employee.FullName
    });



            TempData["Success"] = "Task updated successfully.";

            return RedirectToAction(
                nameof(Index),
                new { projectId = model.ProjectId });
        }

        // GET: /Task/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        // GET: /Task/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        // POST: /Task/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            int projectId = task.ProjectId;

            await _taskRepository.DeleteAsync(task);

            TempData["Success"] = "Task deleted successfully.";

            return RedirectToAction(
                nameof(Index),
                new { projectId });
        }

        private async Task LoadDropdownsAsync(ProjectTaskViewModel model)
        {
            var projects = await _projectRepository.GetAllAsync();
            var employees = await _employeeRepository.GetAllAsync();

            ViewBag.Projects = new SelectList(
                projects, "Id", "ProjectName", model.ProjectId);

            ViewBag.Employees = new SelectList(
                employees, "Id", "FullName", model.AssignedEmployeeId);

            ViewBag.Priorities = new SelectList(
                ValidPriorities, model.Priority);

            ViewBag.Statuses = new SelectList(
                ValidStatuses, model.Status);
        }

        private void ValidateTask(ProjectTaskViewModel model)
        {
            if (!ValidPriorities.Contains(model.Priority))
            {
                ModelState.AddModelError(
                    nameof(model.Priority), "Select a valid priority.");
            }

            if (!ValidStatuses.Contains(model.Status))
            {
                ModelState.AddModelError(
                    nameof(model.Status), "Select a valid task status.");
            }

            if (model.DueDate == default)
            {
                ModelState.AddModelError(
                    nameof(model.DueDate), "Due date is required.");
            }
        }
    }
}
