
using System.ComponentModel.DataAnnotations;

namespace NexusERP_D2.Models.ViewModels
{
    public class ProjectTaskViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Task Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Assigned Employee")]
        public int AssignedEmployeeId { get; set; }

        [Required]
        [StringLength(20)]
        public string Priority { get; set; } = "Medium";

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
    }
}
