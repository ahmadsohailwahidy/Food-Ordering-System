using Microsoft.AspNetCore.Mvc;
using FoodOrderingSystem.Services;
using static FoodOrderingSystem.Services.OrderService;

namespace FoodOrderingSystem.Controllers
{
    /// <summary>
    /// کنترلر مدیریت سفارشات
    /// </summary>
    public class OrderController : Controller
    {
        private readonly OrderService _orderService;
        private readonly CustomerService _customerService;
        private readonly RestaurantService _restaurantService;

        public OrderController(
            OrderService orderService,
            CustomerService customerService,
            RestaurantService restaurantService)
        {
            _orderService = orderService;
            _customerService = customerService;
            _restaurantService = restaurantService;
        }

        /// <summary>
        /// لیست سفارشات
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var orders = await _orderService.GetAllOrders();
                return View(orders);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View(new List<OrderListDto>());
            }
        }

        /// <summary>
        /// جزئیات سفارش
        /// نمایش Trigger Results (Order Status Log)
        /// نمایش Stored Function (Calculate Total)
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var order = await _orderService.GetOrderDetails(id);

                if (order == null)
                {
                    TempData["Error"] = "سفارش مورد نظر یافت نشد!";
                    return RedirectToAction("Index");
                }

                // دریافت تاریخچه وضعیت (Trigger: trg_LogOrderStatusChange)
                var statusHistory = await _orderService.GetOrderStatusHistory(id);
                ViewBag.StatusHistory = statusHistory;

                // محاسبه مجموع با Stored Function
                var calculatedTotal = await _orderService.CalculateOrderTotal(id);
                ViewBag.CalculatedTotal = calculatedTotal;

                return View(order);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطا: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// صفحه فرم ثبت سفارش جدید
        /// </summary>
        public async Task<IActionResult> Create()
        {
            try
            {
                var customers = await _customerService.GetAllCustomers();
                var restaurants = await _restaurantService.GetAllRestaurants();

                ViewBag.Customers = customers;
                ViewBag.Restaurants = restaurants;

                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطا: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// ثبت سفارش جدید
        /// اجرای Stored Procedure: sp_PlaceOrder
        /// </summary>
        /// <summary>
        /// ثبت سفارش جدید
        /// اجرای Stored Procedure: sp_PlaceOrder
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int customerId,
            int restaurantId,
            string deliveryAddress,
            string itemsJson)
        {
            try
            {
                // Validation اولیه
                if (customerId <= 0 || restaurantId <= 0)
                {
                    TempData["Error"] = "لطفاً مشتری و رستوران را انتخاب کنید!";
                    return RedirectToAction("Create");
                }

                if (string.IsNullOrWhiteSpace(deliveryAddress))
                {
                    TempData["Error"] = "لطفاً آدرس تحویل را وارد کنید!";
                    return RedirectToAction("Create");
                }

                if (string.IsNullOrWhiteSpace(itemsJson))
                {
                    TempData["Error"] = "لطفاً حداقل یک غذا انتخاب کنید!";
                    return RedirectToAction("Create");
                }

                // Parse JSON items
                List<OrderItemInput>? items = null;

                try
                {
                    items = System.Text.Json.JsonSerializer.Deserialize<List<OrderItemInput>>(itemsJson);
                }
                catch
                {
                    TempData["Error"] = "خطا در پردازش اطلاعات غذاها!";
                    return RedirectToAction("Create");
                }

                if (items == null || items.Count == 0)
                {
                    TempData["Error"] = "لطفاً حداقل یک غذا انتخاب کنید!";
                    return RedirectToAction("Create");
                }

                // اجرای Stored Procedure
                var result = await _orderService.PlaceOrder(
                    customerId,
                    restaurantId,
                    deliveryAddress,
                    items
                );

                if (result.success)
                {
                    // فقط پیام موفقیت
                    TempData["Success"] = $"✅ {result.message} | شماره سفارش: #{result.orderId} | مبلغ: {result.totalAmount:N2} AFN";
                    return RedirectToAction("Details", new { id = result.orderId });
                }
                else
                {
                    // فقط پیام خطا
                    TempData["Error"] = result.message;
                    return RedirectToAction("Create");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطای غیرمنتظره: {ex.Message}";
                return RedirectToAction("Create");
            }
        }

        /// <summary>
        /// اختصاص پیک به سفارش
        /// اجرای Stored Procedure: sp_AssignDelivery
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AssignDelivery(int orderId)
        {
            try
            {
                var result = await _orderService.AssignDelivery(orderId);

                if (result.success)
                {
                    TempData["Success"] = result.message;
                }
                else
                {
                    TempData["Error"] = result.message;
                }

                return RedirectToAction("Details", new { id = orderId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطا: {ex.Message}";
                return RedirectToAction("Details", new { id = orderId });
            }
        }

        /// <summary>
        /// لغو سفارش
        /// اجرای Stored Procedure: sp_CancelOrder
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Cancel(int orderId)
        {
            try
            {
                var result = await _orderService.CancelOrder(orderId);

                if (result.success)
                {
                    TempData["Success"] = result.message;
                }
                else
                {
                    TempData["Error"] = result.message;
                }

                return RedirectToAction("Details", new { id = orderId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطا: {ex.Message}";
                return RedirectToAction("Details", new { id = orderId });
            }
        }

        /// <summary>
        /// API برای دریافت غذاهای رستوران (AJAX)
        /// </summar
        [HttpGet]
        public async Task<IActionResult> GetFoodItems(int restaurantId)
        {
            try
            {
                var foods = await _restaurantService.GetFoodItemsByRestaurant(restaurantId);
                return Json(foods);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
    }
}