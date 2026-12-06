using Dapper;
using Npgsql;

namespace FoodOrderingSystem.Services
{
    /// <summary>
    /// سرویس گزارشات و آمار
    /// </summary>
    public class ReportService
    {
        private readonly NpgsqlConnection _connection;

        public ReportService(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        public async Task<List<RestaurantRevenueDto>> GetRestaurantRevenue()
        {
            var query = @"
                SELECT 
                    r.restaurant_id AS RestaurantId,
                    r.name AS RestaurantName,
                    COUNT(DISTINCT o.order_id) AS TotalOrders,
                    COALESCE(SUM(o.total_amount), 0) AS TotalRevenue,
                    COALESCE(AVG(o.total_amount), 0) AS AvgOrderValue,
                    COALESCE(AVG(rev.rating), 0) AS AvgRating
                FROM Restaurant r
                LEFT JOIN Orders o ON r.restaurant_id = o.restaurant_id 
                    AND o.status = 'Delivered'
                LEFT JOIN Review rev ON r.restaurant_id = rev.restaurant_id
                GROUP BY r.restaurant_id, r.name
                HAVING COUNT(DISTINCT o.order_id) > 0
                ORDER BY TotalRevenue DESC";

            var results = await _connection.QueryAsync<RestaurantRevenueDto>(query);
            return results.ToList();
        }

        public async Task<List<PopularFoodDto>> GetPopularFoods(int limit = 10)
        {
            var query = @"
                SELECT 
                    f.food_id AS FoodId,
                    f.name AS FoodName,
                    r.name AS RestaurantName,
                    COUNT(oi.order_item_id) AS TimesOrdered,
                    SUM(oi.quantity) AS TotalQuantitySold,
                    SUM(oi.quantity * oi.price) AS TotalRevenue
                FROM FoodItem f
                JOIN Menu m ON f.menu_id = m.menu_id
                JOIN Restaurant r ON m.restaurant_id = r.restaurant_id
                JOIN OrderItem oi ON f.food_id = oi.food_id
                JOIN Orders o ON oi.order_id = o.order_id
                WHERE o.status = 'Delivered'
                GROUP BY f.food_id, f.name, r.name
                ORDER BY TimesOrdered DESC
                LIMIT @Limit";

            var results = await _connection.QueryAsync<PopularFoodDto>(
                query,
                new { Limit = limit }
            );
            return results.ToList();
        }

        public async Task<DashboardStatsDto> GetDashboardStats()
        {
            var stats = new DashboardStatsDto();

            stats.TotalCustomers = await _connection.QuerySingleAsync<int>(
                "SELECT COUNT(*) FROM Customer"
            );

            stats.TotalRestaurants = await _connection.QuerySingleAsync<int>(
                "SELECT COUNT(*) FROM Restaurant WHERE is_active = true"
            );

            stats.TotalOrders = await _connection.QuerySingleAsync<int>(
                "SELECT COUNT(*) FROM Orders"
            );

            stats.TotalRevenue = await _connection.QuerySingleAsync<decimal>(
                "SELECT COALESCE(SUM(total_amount), 0) FROM Orders WHERE status = 'Delivered'"
            );

            stats.PendingOrders = await _connection.QuerySingleAsync<int>(
                "SELECT COUNT(*) FROM Orders WHERE status IN ('Pending', 'Confirmed', 'Preparing')"
            );

            return stats;
        }
    }

    // ========================================
    // DTOs - باید خارج از کلاس ReportService باشند
    // ========================================

    public class RestaurantRevenueDto
    {
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AvgOrderValue { get; set; }
        public decimal AvgRating { get; set; }
    }

    public class PopularFoodDto
    {
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public string RestaurantName { get; set; } = string.Empty;
        public int TimesOrdered { get; set; }
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class DashboardStatsDto
    {
        public int TotalCustomers { get; set; }
        public int TotalRestaurants { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
    }
}