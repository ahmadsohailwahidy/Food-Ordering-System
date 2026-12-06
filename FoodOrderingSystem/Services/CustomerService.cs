using Dapper;
using FoodOrderingSystem.Models;
using FoodOrderingSystem.Models.ViewModels;
using Npgsql;

namespace FoodOrderingSystem.Services
{
    /// <summary>
    /// سرویس مدیریت مشتریان
    /// شامل تمام عملیات مربوط به Customer
    /// </summary>
    public class CustomerService
    {
        private readonly NpgsqlConnection _connection;

        // Constructor - دریافت اتصال دیتابیس
        public CustomerService(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        /// <summary>
        /// دریافت لیست تمام مشتریان
        /// </summary>
        public async Task<List<CustomerViewModel>> GetAllCustomers()
        {
            var query = @"
                SELECT 
                    u.user_id AS UserId,
                    u.name AS Name,
                    u.email AS Email,
                    u.phone AS Phone,
                    c.address AS Address,
                    c.loyalty_points AS LoyaltyPoints,
                    COUNT(DISTINCT o.order_id) AS TotalOrders,
                    COALESCE(SUM(o.total_amount), 0) AS TotalSpent
                FROM ""User"" u
                JOIN Customer c ON u.user_id = c.user_id
                LEFT JOIN Orders o ON c.user_id = o.customer_id
                GROUP BY u.user_id, u.name, u.email, u.phone, c.address, c.loyalty_points
                ORDER BY u.name";

            var customers = await _connection.QueryAsync<CustomerViewModel>(query);
            return customers.ToList();
        }

        /// <summary>
        /// دریافت جزئیات یک مشتری
        /// </summary>
        public async Task<CustomerViewModel?> GetCustomerById(int userId)
        {
            var query = @"
                SELECT 
                    u.user_id AS UserId,
                    u.name AS Name,
                    u.email AS Email,
                    u.phone AS Phone,
                    c.address AS Address,
                    c.loyalty_points AS LoyaltyPoints,
                    COUNT(DISTINCT o.order_id) AS TotalOrders,
                    COALESCE(SUM(o.total_amount), 0) AS TotalSpent
                FROM ""User"" u
                JOIN Customer c ON u.user_id = c.user_id
                LEFT JOIN Orders o ON c.user_id = o.customer_id
                WHERE u.user_id = @UserId
                GROUP BY u.user_id, u.name, u.email, u.phone, c.address, c.loyalty_points";

            var customer = await _connection.QueryFirstOrDefaultAsync<CustomerViewModel>(
                query,
                new { UserId = userId }
            );

            return customer;
        }

        /// <summary>
        /// اضافه کردن مشتری جدید
        /// </summary>
        public async Task<(bool success, string message, int userId)> CreateCustomer(
            string name,
            string email,
            string phone,
            string password,
            string address)
        {
            try
            {
                await _connection.OpenAsync();

                using var transaction = await _connection.BeginTransactionAsync();

                try
                {
                    // 1. اضافه کردن User
                    var userQuery = @"
                        INSERT INTO ""User"" (name, email, phone, password, created_at)
                        VALUES (@Name, @Email, @Phone, @Password, CURRENT_TIMESTAMP)
                        RETURNING user_id";

                    var userId = await _connection.QuerySingleAsync<int>(
                        userQuery,
                        new { Name = name, Email = email, Phone = phone, Password = password },
                        transaction
                    );

                    // 2. اضافه کردن Customer
                    var customerQuery = @"
                        INSERT INTO Customer (user_id, address, loyalty_points)
                        VALUES (@UserId, @Address, 0)";

                    await _connection.ExecuteAsync(
                        customerQuery,
                        new { UserId = userId, Address = address },
                        transaction
                    );

                    // Commit transaction
                    await transaction.CommitAsync();

                    return (true, "مشتری با موفقیت اضافه شد!", userId);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return (false, $"خطا: {ex.Message}", 0);
                }
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        /// <summary>
        /// تعداد کل مشتریان
        /// </summary>
        public async Task<int> GetCustomerCount()
        {
            var query = "SELECT COUNT(*) FROM Customer";
            var count = await _connection.QuerySingleAsync<int>(query);
            return count;
        }
    }
}