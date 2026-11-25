
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NexusERP_D2.Models;
using NexusERP_D2.Models.ViewModels;
using NexusERP_D2.Repositories;

namespace NexusERP_D2.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IDepartmentRepository _departmentRepository;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IDepartmentRepository departmentRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _departmentRepository = departmentRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            await LoadDepartmentsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterViewModel model)
        {
            var departments = await _departmentRepository.GetAllAsync();

            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(model.Department);
                return View(model);
            }

            // Verify that the selected department actually exists.
            bool departmentExists = departments.Any(
                d => d.Name == model.Department);

            if (!departmentExists)
            {
                ModelState.AddModelError(
                    nameof(model.Department),
                    "Please select a valid department.");

                await LoadDepartmentsAsync(model.Department);
                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                UserName = model.Email,
                Email = model.Email,
                Department = model.Department
            };

            var result = await _userManager.CreateAsync(
                user, model.Password);

            if (result.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user, "Employee");

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    foreach (var error in roleResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                    await LoadDepartmentsAsync(model.Department);
                    return View(model);
                }

                await _signInManager.SignInAsync(user, false);

                return RedirectToAction("Index", "Dashboard");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            await LoadDepartmentsAsync(model.Department);
            return View(model);
        }

        private async Task LoadDepartmentsAsync(
            string? selectedDepartment = null)
        {
            var departments = await _departmentRepository.GetAllAsync();

            ViewBag.Departments = new SelectList(
                departments,
                "Name",
                "Name",
                selectedDepartment);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError(
                "",
                "Invalid email or password.");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
