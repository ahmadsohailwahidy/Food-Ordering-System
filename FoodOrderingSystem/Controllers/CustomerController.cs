using Microsoft.AspNetCore.Mvc;
using FoodOrderingSystem.Services;

namespace FoodOrderingSystem.Controllers
{
    /// <summary>
    /// کنترلر مدیریت مشتریان
    /// </summary>
    public class CustomerController : Controller
    {
        private readonly CustomerService _customerService;

        // Constructor - دریافت CustomerService
        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        /// <summary>
        /// صفحه لیست مشتریان
        /// آدرس: /Customer/Index یا /Customer
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var customers = await _customerService.GetAllCustomers();
                return View(customers);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا در دریافت لیست مشتریان: {ex.Message}";
                return View(new List<Models.ViewModels.CustomerViewModel>());
            }
        }

        /// <summary>
        /// صفحه جزئیات مشتری
        /// آدرس: /Customer/Details/1
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var customer = await _customerService.GetCustomerById(id);

                if (customer == null)
                {
                    TempData["Error"] = "مشتری مورد نظر یافت نشد!";
                    return RedirectToAction("Index");
                }

                return View(customer);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطا: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// صفحه فرم اضافه کردن مشتری (GET)
        /// آدرس: /Customer/Create
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// ذخیره مشتری جدید (POST)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string name,
            string email,
            string phone,
            string password,
            string address)
        {
            try
            {
                // اعتبارسنجی
                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(phone) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(address))
                {
                    TempData["Error"] = "لطفاً تمام فیلدها را پر کنید!";
                    return View();
                }

                var result = await _customerService.CreateCustomer(
                    name, email, phone, password, address
                );

                if (result.success)
                {
                    TempData["Success"] = result.message;
                    return RedirectToAction("Details", new { id = result.userId });
                }
                else
                {
                    TempData["Error"] = result.message;
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطا: {ex.Message}";
                return View();
            }
        }
    }
}