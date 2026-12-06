namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// Customer - Subclass of User
    /// مشتری (زیرکلاس از User)
    /// </summary>
    public class Customer
    {
        public int UserId { get; set; }
        public string Address { get; set; } = string.Empty;
        public int LoyaltyPoints { get; set; }

        // Navigation property - برای نمایش اطلاعات User
        public User? User { get; set; }
    }
}