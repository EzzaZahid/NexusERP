
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NexusERP_D2.Hubs;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Employee")]
    public class MyTasksController : Controller
    {
        private readonly IProjectTaskRepository _taskRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHubContext<TaskHub> _hubContext;

        private static readonly string[] AllowedStatuses =
        {
            "In Progress",
            "On Hold",
            "Completed"
        };

        public MyTasksController(
            IProjectTaskRepository taskRepository,
            IEmployeeRepository employeeRepository,
            IHubContext<TaskHub> hubContext)
        {
            _taskRepository = taskRepository;
            _employeeRepository = employeeRepository;
            _hubContext = hubContext;
        }

        // GET: MyTasks
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var employee =
                await _employeeRepository
                    .GetByApplicationUserIdAsync(userId);

            if (employee == null)
                return Forbid();

            // Retrieve only tasks assigned to this employee.
            var myTasks =
                await _taskRepository
                    .GetByEmployeeIdAsync(employee.Id);

            return View(myTasks);
        }

        // POST: MyTasks/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            string status)
        {
            if (!AllowedStatuses.Contains(status))
            {
                return BadRequest(new
                {
                    message = "Invalid task status."
                });
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var employee =
                await _employeeRepository
                    .GetByApplicationUserIdAsync(userId);

            if (employee == null)
                return Forbid();

            // Fetch the task only if it belongs to this employee.
            var task =
                await _taskRepository
                    .GetAssignedTaskAsync(id, employee.Id);

            if (task == null)
            {
                return NotFound(new
                {
                    message = "Task not found or not assigned to you."
                });
            }

            task.Status = status;

            await _taskRepository.UpdateAsync(task);

            // Notify connected Admin users through SignalR.
            await _hubContext.Clients
                .Group("task-admins")
                .SendAsync("TaskStatusUpdated", new
                {
                    taskId = task.Id,
                    title = task.Title,
                    status = task.Status,
                    employee = employee.FullName
                });

            return Json(new
            {
                success = true,
                message = "Task status updated successfully.",
                taskId = task.Id,
                status = task.Status
            });
        }
    }
}
