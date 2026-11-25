
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NexusERP_D2.Controllers
{
    public class ClaimsDemoController : Controller
    {
        [HttpGet]
        [Authorize(Policy = "ManageEmployeesPolicy")]
        public IActionResult ManageEmployees()
        {
            return Content(
                "Access Granted! ManageEmployeesPolicy authorization successful.");
        }
    }
}
