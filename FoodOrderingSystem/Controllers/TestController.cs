using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace FoodOrderingSystem.Controllers
{
    public class TestController : Controller
    {
        private readonly NpgsqlConnection _connection;

        // Constructor - اتصال دیتابیس رو دریافت می‌کنه
        public TestController(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        // صفحه تست
        public async Task<IActionResult> Index()
        {
            try
            {
                // باز کردن اتصال
                await _connection.OpenAsync();

                // اجرای یک کوئری ساده
                var command = new NpgsqlCommand("SELECT COUNT(*) FROM \"User\"", _connection);
                var userCount = await command.ExecuteScalarAsync();

                // بستن اتصال
                await _connection.CloseAsync();

                // نمایش نتیجه
                ViewBag.Message = $"✅ اتصال موفق! تعداد کاربران: {userCount}";
                ViewBag.Success = true;
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"❌ خطا در اتصال: {ex.Message}";
                ViewBag.Success = false;
            }

            return View();
        }
    }
}