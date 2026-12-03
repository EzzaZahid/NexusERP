using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusERP_D2.Data;

namespace NexusERP_D2.ViewComponents
{
    public class UpcomingTasksViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public UpcomingTasksViewComponent(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var tasks = await _context.ProjectTasks
                .AsNoTracking()
                .Include(t => t.Project)
                .Include(t => t.AssignedEmployee)
                .Where(t => t.Status != "Completed")
                .OrderBy(t => t.DueDate)
                .Take(8)
                .ToListAsync();

            return View(tasks);
        }
    }
}