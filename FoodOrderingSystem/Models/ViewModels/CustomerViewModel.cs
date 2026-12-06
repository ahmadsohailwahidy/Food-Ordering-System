namespace FoodOrderingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel برای نمایش اطلاعات کامل مشتری
    /// ترکیب User + Customer
    /// </summary>
    public class CustomerViewModel
    {
        // از User
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // از Customer
        public string Address { get; set; } = string.Empty;
        public int LoyaltyPoints { get; set; }

        // اضافی برای نمایش
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
    }
}