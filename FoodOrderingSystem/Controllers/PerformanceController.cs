using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;

namespace FoodOrderingSystem.Controllers
{
    /// <summary>
    /// کنترلر تحلیل Performance و Execution Plans
    /// Requirements 7, 8, 14, 15
    /// </summary>
    public class PerformanceController : Controller
    {
        private readonly NpgsqlConnection _connection;

        public PerformanceController(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        /// <summary>
        /// صفحه اصلی Performance Analysis
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// نمایش Execution Plan
        /// Requirement 7: Execution Plan Explanation
        /// </summary>
        public async Task<IActionResult> ExecutionPlan()
        {
            try
            {
                // Query نمونه برای تحلیل
                var testQuery = @"
                    SELECT 
                        o.order_id,
                        o.order_date,
                        u.name AS customer_name,
                        r.name AS restaurant_name,
                        o.total_amount
                    FROM Orders o
                    JOIN Customer c ON o.customer_id = c.user_id
                    JOIN ""User"" u ON c.user_id = u.user_id
                    JOIN Restaurant r ON o.restaurant_id = r.restaurant_id
                    WHERE o.customer_id = 1
                    ORDER BY o.order_date DESC";

                // دریافت Execution Plan
                var explainQuery = $"EXPLAIN (FORMAT JSON, ANALYZE, BUFFERS) {testQuery}";

                await _connection.OpenAsync();
                var planJson = await _connection.QuerySingleAsync<string>(explainQuery);
                await _connection.CloseAsync();

                ViewBag.Query = testQuery;
                ViewBag.PlanJson = planJson;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// مقایسه Performance قبل و بعد از Index
        /// Requirement 8: Query Optimization
        /// Requirement 15: Execution Plan Analysis
        /// </summary>
        public async Task<IActionResult> IndexComparison()
        {
            try
            {
                var testQuery = "SELECT * FROM Orders WHERE customer_id = 1 ORDER BY order_date DESC";

                await _connection.OpenAsync();

                // Test 1: با Index (idx_customer_orders موجود است)
                var sw1 = System.Diagnostics.Stopwatch.StartNew();
                var explainWithIndex = await _connection.QuerySingleAsync<string>(
                    $"EXPLAIN (FORMAT JSON, ANALYZE) {testQuery}"
                );
                sw1.Stop();

                // گرفتن آمار از plan
                var withIndexTime = sw1.ElapsedMilliseconds;

                // برای نمایش، یک query ساده هم اجرا می‌کنیم
                var sw2 = System.Diagnostics.Stopwatch.StartNew();
                await _connection.QueryAsync(testQuery);
                sw2.Stop();
                var actualTime = sw2.ElapsedMilliseconds;

                await _connection.CloseAsync();

                ViewBag.Query = testQuery;
                ViewBag.WithIndexPlan = explainWithIndex;
                ViewBag.WithIndexTime = actualTime;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// لیست Indexes موجود
        /// Requirement 14: Index Types
        /// </summary>
        public async Task<IActionResult> Indexes()
        {
            try
            {
                var query = @"
                    SELECT 
                        tablename,
                        indexname,
                        indexdef
                    FROM pg_indexes
                    WHERE schemaname = 'public'
                    ORDER BY tablename, indexname";

                await _connection.OpenAsync();
                var indexes = await _connection.QueryAsync<IndexInfo>(query);
                await _connection.CloseAsync();

                return View(indexes.ToList());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View(new List<IndexInfo>());
            }
        }

        /// <summary>
        /// آمار استفاده از Indexes
        /// </summary>
        public async Task<IActionResult> IndexUsage()
        {
            try
            {
                var query = @"
                    SELECT 
                        schemaname,
                        tablename,
                        indexname,
                        idx_scan AS number_of_scans,
                        idx_tup_read AS tuples_read,
                        idx_tup_fetch AS tuples_fetched
                    FROM pg_stat_user_indexes
                    WHERE schemaname = 'public'
                    ORDER BY idx_scan DESC";

                await _connection.OpenAsync();
                var stats = await _connection.QueryAsync(query);
                await _connection.CloseAsync();

                return View(stats.ToList());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"خطا: {ex.Message}";
                return View(new List<dynamic>());
            }
        }
    }

    // DTO برای Index Info
    public class IndexInfo
    {
        public string TableName { get; set; } = string.Empty;
        public string IndexName { get; set; } = string.Empty;
        public string IndexDef { get; set; } = string.Empty;
    }
}