using Microsoft.AspNetCore.Mvc;
using FoodOrderingSystem.Services;
using static FoodOrderingSystem.Services.ReportService;

namespace FoodOrderingSystem.Controllers
{
    /// <summary>
    /// کنترلر Dashboard با نمودارها
    /// </summary>
    public class DashboardController : Controller
    {
        private readonly ReportService _reportService;

        public DashboardController(ReportService reportService)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// صفحه اصلی Dashboard
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var stats = await _reportService.GetDashboardStats();
                return View(stats);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View(new DashboardStatsDto());
            }
        }

        /// <summary>
        /// گزارش درآمد رستوران‌ها با نمودار
        /// </summary>
        public async Task<IActionResult> RestaurantRevenue()
        {
            try
            {
                var data = await _reportService.GetRestaurantRevenue();
                return View(data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View(new List<RestaurantRevenueDto>());
            }
        }

        /// <summary>
        /// گزارش محبوب‌ترین غذاها
        /// </summary>
        public async Task<IActionResult> PopularFoods()
        {
            try
            {
                var data = await _reportService.GetPopularFoods();
                return View(data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View(new List<PopularFoodDto>());
            }
        }
    }
}