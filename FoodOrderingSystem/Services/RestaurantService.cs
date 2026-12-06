using Dapper;
using FoodOrderingSystem.Models;
using Npgsql;

namespace FoodOrderingSystem.Services
{
    /// <summary>
    /// سرویس مدیریت رستوران‌ها
    /// </summary>
    public class RestaurantService
    {
        private readonly NpgsqlConnection _connection;

        public RestaurantService(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        /// <summary>
        /// دریافت لیست تمام رستوران‌ها
        /// </summary>
        public async Task<List<Restaurant>> GetAllRestaurants()
        {
            var query = @"
                SELECT 
                    restaurant_id AS RestaurantId,
                    owner_id AS OwnerId,
                    name AS Name,
                    address AS Address,
                    phone AS Phone,
                    rating AS Rating,
                    cuisine_type AS CuisineType,
                    is_active AS IsActive,
                    created_at AS CreatedAt
                FROM Restaurant
                ORDER BY name";

            var restaurants = await _connection.QueryAsync<Restaurant>(query);
            return restaurants.ToList();
        }

        /// <summary>
        /// دریافت جزئیات رستوران با غذاهایش
        /// </summary>
        public async Task<Restaurant?> GetRestaurantById(int restaurantId)
        {
            var query = @"
                SELECT 
                    restaurant_id AS RestaurantId,
                    owner_id AS OwnerId,
                    name AS Name,
                    address AS Address,
                    phone AS Phone,
                    rating AS Rating,
                    cuisine_type AS CuisineType,
                    is_active AS IsActive,
                    created_at AS CreatedAt
                FROM Restaurant
                WHERE restaurant_id = @RestaurantId";

            var restaurant = await _connection.QueryFirstOrDefaultAsync<Restaurant>(
                query,
                new { RestaurantId = restaurantId }
            );

            return restaurant;
        }

        /// <summary>
        /// دریافت غذاهای یک رستوران
        /// Query از Requirement 4: Relational Algebra
        /// σ(restaurant_id = X)(Restaurant ⨝ Menu ⨝ FoodItem)
        /// </summary>
        public async Task<List<FoodItem>> GetFoodItemsByRestaurant(int restaurantId)
        {
            var query = @"
                SELECT 
                    f.food_id AS FoodId,
                    f.menu_id AS MenuId,
                    f.name AS Name,
                    f.description AS Description,
                    f.price AS Price,
                    f.image_url AS ImageUrl,
                    f.is_available AS IsAvailable,
                    f.preparation_time AS PreparationTime,
                    f.stock_quantity AS StockQuantity
                FROM FoodItem f
                JOIN Menu m ON f.menu_id = m.menu_id
                WHERE m.restaurant_id = @RestaurantId
                ORDER BY f.name";

            var foods = await _connection.QueryAsync<FoodItem>(
                query,
                new { RestaurantId = restaurantId }
            );

            return foods.ToList();
        }

        /// <summary>
        /// بررسی موجود بودن رستوران
        /// استفاده از Stored Function: fn_IsRestaurantAvailable
        /// Requirement 11: Stored Functions
        /// </summary>
        public async Task<bool> IsRestaurantAvailable(int restaurantId)
        {
            var query = "SELECT fn_IsRestaurantAvailable(@RestaurantId)";
            var result = await _connection.QuerySingleAsync<bool>(
                query,
                new { RestaurantId = restaurantId }
            );
            return result;
        }

        /// <summary>
        /// دریافت میانگین امتیاز رستوران
        /// استفاده از Stored Function: fn_GetRestaurantAvgRating
        /// Requirement 11: Stored Functions
        /// </summary>
        public async Task<decimal> GetRestaurantAvgRating(int restaurantId)
        {
            var query = "SELECT fn_GetRestaurantAvgRating(@RestaurantId)";
            var result = await _connection.QuerySingleAsync<decimal>(
                query,
                new { RestaurantId = restaurantId }
            );
            return result;
        }

        /// <summary>
        /// تعداد کل رستوران‌ها
        /// </summary>
        public async Task<int> GetRestaurantCount()
        {
            var query = "SELECT COUNT(*) FROM Restaurant";
            return await _connection.QuerySingleAsync<int>(query);
        }
    }
}