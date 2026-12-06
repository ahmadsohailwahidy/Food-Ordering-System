using Dapper;
using FoodOrderingSystem.Models;
using Npgsql;
using System.Text.Json;

namespace FoodOrderingSystem.Services
{
    /// <summary>
    /// سرویس مدیریت سفارشات
    /// شامل اجرای Stored Procedures و Transactions
    /// </summary>
    public class OrderService
    {
        private readonly NpgsqlConnection _connection;

        public OrderService(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        /// <summary>
        /// دریافت لیست تمام سفارشات
        /// </summary>
        public async Task<List<OrderListDto>> GetAllOrders()
        {
            var query = @"
                SELECT 
                    o.order_id AS OrderId,
                    o.order_date AS OrderDate,
                    o.status AS Status,
                    o.total_amount AS TotalAmount,
                    o.delivery_address AS DeliveryAddress,
                    u.name AS CustomerName,
                    r.name AS RestaurantName,
                    du.name AS DeliveryPersonName
                FROM Orders o
                JOIN Customer c ON o.customer_id = c.user_id
                JOIN ""User"" u ON c.user_id = u.user_id
                JOIN Restaurant r ON o.restaurant_id = r.restaurant_id
                LEFT JOIN DeliveryPerson dp ON o.delivery_person_id = dp.user_id
                LEFT JOIN ""User"" du ON dp.user_id = du.user_id
                ORDER BY o.order_date DESC";

            var orders = await _connection.QueryAsync<OrderListDto>(query);
            return orders.ToList();
        }

        /// <summary>
        /// دریافت جزئیات سفارش
        /// </summary>
        public async Task<OrderDetailsDto?> GetOrderDetails(int orderId)
        {
            var query = @"
                SELECT 
                    o.order_id AS OrderId,
                    o.order_date AS OrderDate,
                    o.status AS Status,
                    o.total_amount AS TotalAmount,
                    o.delivery_address AS DeliveryAddress,
                    o.estimated_delivery_time AS EstimatedDeliveryTime,
                    u.name AS CustomerName,
                    u.email AS CustomerEmail,
                    u.phone AS CustomerPhone,
                    c.loyalty_points AS LoyaltyPoints,
                    r.restaurant_id AS RestaurantId,
                    r.name AS RestaurantName,
                    r.phone AS RestaurantPhone,
                    du.name AS DeliveryPersonName,
                    dp.vehicle_type AS VehicleType,
                    dp.rating AS DeliveryRating
                FROM Orders o
                JOIN Customer c ON o.customer_id = c.user_id
                JOIN ""User"" u ON c.user_id = u.user_id
                JOIN Restaurant r ON o.restaurant_id = r.restaurant_id
                LEFT JOIN DeliveryPerson dp ON o.delivery_person_id = dp.user_id
                LEFT JOIN ""User"" du ON dp.user_id = du.user_id
                WHERE o.order_id = @OrderId";

            var order = await _connection.QueryFirstOrDefaultAsync<OrderDetailsDto>(
                query,
                new { OrderId = orderId }
            );

            if (order != null)
            {
                // دریافت آیتم‌های سفارش
                var itemsQuery = @"
                    SELECT 
                        oi.order_item_id AS OrderItemId,
                        f.name AS FoodName,
                        oi.quantity AS Quantity,
                        oi.price AS Price,
                        oi.special_instructions AS SpecialInstructions
                    FROM OrderItem oi
                    JOIN FoodItem f ON oi.food_id = f.food_id
                    WHERE oi.order_id = @OrderId";

                order.Items = (await _connection.QueryAsync<OrderItemDto>(
                    itemsQuery,
                    new { OrderId = orderId }
                )).ToList();
            }

            return order;
        }

        /// <summary>
        /// ثبت سفارش جدید با Stored Procedure
        /// Requirement 9: Stored Procedures
        /// Requirement 13: Transactions (ACID)
        /// </summary>
        public async Task<(bool success, int orderId, decimal totalAmount, string message)> PlaceOrder(
            int customerId,
            int restaurantId,
            string deliveryAddress,
            List<OrderItemInput> items)
        {
            try
            {
                await _connection.OpenAsync();

                // تبدیل لیست به JSON برای Stored Procedure
                var itemsJson = JsonSerializer.Serialize(items.Select(i => new
                {
                    food_id = i.FoodId,
                    quantity = i.Quantity
                }));

                // اجرای Stored Procedure با Dapper
                var parameters = new DynamicParameters();
                parameters.Add("p_customer_id", customerId);
                parameters.Add("p_restaurant_id", restaurantId);
                parameters.Add("p_delivery_address", deliveryAddress);
                parameters.Add("p_food_items", itemsJson);
                parameters.Add("p_order_id", dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.InputOutput);
                parameters.Add("p_total_amount", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.InputOutput);

                await _connection.ExecuteAsync(
                    "CALL sp_PlaceOrder(@p_customer_id, @p_restaurant_id, @p_delivery_address, @p_food_items::jsonb, @p_order_id, @p_total_amount)",
                    parameters
                );

                var orderId = parameters.Get<int>("p_order_id");
                var totalAmount = parameters.Get<decimal>("p_total_amount");

                return (true, orderId, totalAmount, "سفارش با موفقیت ثبت شد!");
            }
            catch (Exception ex)
            {
                return (false, 0, 0, $"خطا: {ex.Message}");
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        /// <summary>
        /// اختصاص پیک به سفارش
        /// Requirement 9: Stored Procedures
        /// </summary>
        public async Task<(bool success, int? deliveryPersonId, string message)> AssignDelivery(int orderId)
        {
            try
            {
                await _connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("p_order_id", orderId);
                parameters.Add("p_delivery_person_id", dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.InputOutput);
                parameters.Add("p_success", dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.InputOutput);

                await _connection.ExecuteAsync(
                    "CALL sp_AssignDelivery(@p_order_id, @p_delivery_person_id, @p_success)",
                    parameters
                );

                var success = parameters.Get<bool>("p_success");
                var deliveryPersonId = parameters.Get<int?>("p_delivery_person_id");

                if (success)
                {
                    return (true, deliveryPersonId, $"پیک #{deliveryPersonId} اختصاص داده شد");
                }
                else
                {
                    return (false, null, "هیچ پیک آزادی در دسترس نیست");
                }
            }
            catch (Exception ex)
            {
                return (false, null, $"خطا: {ex.Message}");
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        /// <summary>
        /// لغو سفارش
        /// Requirement 9: Stored Procedures
        /// </summary>
        public async Task<(bool success, string message)> CancelOrder(int orderId)
        {
            try
            {
                await _connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("p_order_id", orderId);
                parameters.Add("p_success", dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.InputOutput);
                parameters.Add("p_message", dbType: System.Data.DbType.String, size: 255, direction: System.Data.ParameterDirection.InputOutput);

                await _connection.ExecuteAsync(
                    "CALL sp_CancelOrder(@p_order_id, @p_success, @p_message)",
                    parameters
                );

                var success = parameters.Get<bool>("p_success");
                var message = parameters.Get<string>("p_message");

                return (success, message);
            }
            catch (Exception ex)
            {
                return (false, $"خطا: {ex.Message}");
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        /// <summary>
        /// دریافت تاریخچه تغییرات وضعیت سفارش
        /// Requirement 12: Triggers (trg_LogOrderStatusChange)
        /// </summary>
        public async Task<List<OrderStatusLogDto>> GetOrderStatusHistory(int orderId)
        {
            var query = @"
                SELECT 
                    log_id AS LogId,
                    order_id AS OrderId,
                    old_status AS OldStatus,
                    new_status AS NewStatus,
                    changed_at AS ChangedAt
                FROM OrderLog
                WHERE order_id = @OrderId
                ORDER BY changed_at DESC";

            var logs = await _connection.QueryAsync<OrderStatusLogDto>(
                query,
                new { OrderId = orderId }
            );

            return logs.ToList();
        }

        /// <summary>
        /// محاسبه مجموع سفارش با Stored Function
        /// Requirement 11: Stored Functions
        /// </summary>
        public async Task<decimal> CalculateOrderTotal(int orderId)
        {
            var query = "SELECT fn_CalculateOrderTotal(@OrderId)";
            var total = await _connection.QuerySingleAsync<decimal>(
                query,
                new { OrderId = orderId }
            );
            return total;
        }
    }

    // ========================================
    // DTOs برای Order
    // ========================================

    public class OrderListDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string RestaurantName { get; set; } = string.Empty;
        public string? DeliveryPersonName { get; set; }
    }

    public class OrderDetailsDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public DateTime? EstimatedDeliveryTime { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public int LoyaltyPoints { get; set; }
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string RestaurantPhone { get; set; } = string.Empty;
        public string? DeliveryPersonName { get; set; }
        public string? VehicleType { get; set; }
        public decimal? DeliveryRating { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? SpecialInstructions { get; set; }
    }

    public class OrderItemInput
    {
        public int FoodId { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderStatusLogDto
    {
        public int LogId { get; set; }
        public int OrderId { get; set; }
        public string? OldStatus { get; set; }
        public string? NewStatus { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}