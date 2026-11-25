
using System.ComponentModel.DataAnnotations;

namespace NexusERP_D2.Models.ViewModels
{
    public class TransactionViewModel
    {
        public List<int> SelectedEmployeeIds { get; set; } = new();

        [Required]
        public string NewStatus { get; set; } = "Inactive";

        public bool SimulateRollback { get; set; }
    }
}
