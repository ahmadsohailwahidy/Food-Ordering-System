using Microsoft.AspNetCore.Mvc;
using FoodOrderingSystem.Services;

namespace FoodOrderingSystem.Controllers
{
    /// <summary>
    /// کنترلر مدیریت رستوران‌ها
    /// </summary>
    public class RestaurantController : Controller
    {
        private readonly RestaurantService _restaurantService;

        public RestaurantController(RestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        /// <summary>
        /// لیست رستوران‌ها
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var restaurants = await _restaurantService.GetAllRestaurants();
                return View(restaurants);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View(new List<Models.Restaurant>());
            }
        }

        /// <summary>
        /// جزئیات رستوران + لیست غذاها
        /// نمایش Stored Function: fn_IsRestaurantAvailable
        /// نمایش Stored Function: fn_GetRestaurantAvgRating
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var restaurant = await _restaurantService.GetRestaurantById(id);

                if (restaurant == null)
                {
                    TempData["Error"] = "رستوران مورد نظر یافت نشد!";
                    return RedirectToAction("Index");
                }

                // دریافت غذاها - Relational Algebra Query
                var foods = await _restaurantService.GetFoodItemsByRestaurant(id);

                // اجرای Stored Functions
                var isAvailable = await _restaurantService.IsRestaurantAvailable(id);
                var avgRating = await _restaurantService.GetRestaurantAvgRating(id);

                ViewBag.Foods = foods;
                ViewBag.IsAvailable = isAvailable;
                ViewBag.AvgRating = avgRating;

                return View(restaurant);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطا: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}