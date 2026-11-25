
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Hubs
{
    public class TaskHub : Hub
    {
        private readonly IEmployeeRepository _employeeRepository;

        public TaskHub(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public override async Task OnConnectedAsync()
        {
            var user = Context.User;

            if (user?.IsInRole("Admin") == true)
            {
                await Groups.AddToGroupAsync(
                    Context.ConnectionId, "task-admins");
            }
            else if (user?.IsInRole("Employee") == true)
            {
                var userId = user.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (!string.IsNullOrEmpty(userId))
                {
                    var employee =
                        await _employeeRepository
                            .GetByApplicationUserIdAsync(userId);

                    if (employee != null)
                    {
                        await Groups.AddToGroupAsync(
                            Context.ConnectionId,
                            $"task-employee-{employee.Id}");
                    }
                }
            }

            await base.OnConnectedAsync();
        }
    }
}
