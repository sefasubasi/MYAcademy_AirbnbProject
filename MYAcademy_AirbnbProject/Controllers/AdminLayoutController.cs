using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class AdminLayoutController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public AdminLayoutController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var dashboardData = await _dashboardService.GetDashboardDataAsync();

            return View(dashboardData);
        }
    }
}