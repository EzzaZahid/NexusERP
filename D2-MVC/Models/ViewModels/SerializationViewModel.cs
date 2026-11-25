
using NexusERP_D2.Models;

namespace NexusERP_D2.Models.ViewModels
{
    public class SerializationViewModel
    {
        public int EmployeeId { get; set; }

        public string JsonData { get; set; } = string.Empty;

        public Employee? DeserializedEmployee { get; set; }
    }
}
