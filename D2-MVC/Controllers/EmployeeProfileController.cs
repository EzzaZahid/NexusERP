
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using NexusERP_D2.Repositories;
using NexusERP_D2.Models;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class EmployeeProfileController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAuthorizationService _authorizationService;

        public EmployeeProfileController(
            IEmployeeRepository employeeRepository,
            IAuthorizationService authorizationService)
        {
            _employeeRepository = employeeRepository;
            _authorizationService = authorizationService;
        }

        // Employee opens their own profile.
        public async Task<IActionResult> MyProfile()
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var employee =
                await _employeeRepository.GetByApplicationUserIdAsync(userId);
            if (employee == null)
            {
                return NotFound(
                    "No employee record is linked to your account. Contact the Admin.");
            }

            return RedirectToAction(
                nameof(Details),
                new { id = employee.Id });
        }

        // Access a specific employee resource.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            var authorizationResult =
                await _authorizationService.AuthorizeAsync(
                    User,
                    employee,
                    "EmployeeAccessPolicy");

            if (!authorizationResult.Succeeded)
                return Forbid();

            return View(employee);
        }
    }
}
