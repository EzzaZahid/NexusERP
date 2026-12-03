using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusERP_D2.Data;
using NexusERP_D2.ViewModels;

namespace NexusERP_D2.ViewComponents
{
    public class DashboardStatsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public DashboardStatsViewComponent(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var stats = new DashboardStatsViewModel
            {
                TotalEmployees =
                    await _context.Employees.CountAsync(),

                TotalDepartments =
                    await _context.Departments.CountAsync(),

                TotalClients =
                    await _context.Clients.CountAsync(),

                TotalProjects =
                    await _context.Projects.CountAsync(),

                TotalTasks =
                    await _context.ProjectTasks.CountAsync(),

                PendingTasks =
                    await _context.ProjectTasks.CountAsync(
                        t => t.Status != "Completed")
            };

            return View(stats);
        }
    }
}