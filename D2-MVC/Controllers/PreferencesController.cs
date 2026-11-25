
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NexusERP_D2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PreferencesController : Controller
    {
        // Display saved preferences
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Theme = Request.Cookies["AdminTheme"] ?? "Light";

            ViewBag.ReportPeriod =
                HttpContext.Session.GetString("ReportPeriod") ?? "Last 7 Days";

            return View();
        }

        // Save theme using a Cookie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveTheme(string theme)
        {
            if (theme != "Light" && theme != "Dark")
            {
                return BadRequest("Invalid theme.");
            }

            CookieOptions options = new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            Response.Cookies.Append("AdminTheme", theme, options);

            TempData["Success"] = "Theme preference saved in Cookie.";

            return RedirectToAction(nameof(Index));
        }

        // Save report period using Session
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveReportPeriod(string period)
        {
            string[] allowedPeriods =
            {
                "Last 7 Days",
                "Last 30 Days",
                "This Month"
            };

            if (!allowedPeriods.Contains(period))
            {
                return BadRequest("Invalid report period.");
            }

            HttpContext.Session.SetString("ReportPeriod", period);

            TempData["Success"] = "Report period saved in Session.";

            return RedirectToAction(nameof(Index));
        }

        // Delete the saved Cookie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearTheme()
        {
            Response.Cookies.Delete("AdminTheme");

            TempData["Success"] = "Theme Cookie deleted.";

            return RedirectToAction(nameof(Index));
        }

        // Clear Session data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearSession()
        {
            HttpContext.Session.Remove("ReportPeriod");

            TempData["Success"] = "Report period removed from Session.";

            return RedirectToAction(nameof(Index));
        }
    }
}
