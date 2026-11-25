using NexusERP_D2.Models;

namespace NexusERP_D2.Models.ViewModels
{
    public class EmployeeAccountLinkViewModel
    {
        public int SelectedEmployeeId { get; set; }

        public string SelectedUserId { get; set; } = string.Empty;

        public List<Employee> UnlinkedEmployees { get; set; } = new();

        public List<ApplicationUser> UnlinkedEmployeeUsers { get; set; } = new();

        public List<Employee> LinkedEmployees { get; set; } = new();
    }
}