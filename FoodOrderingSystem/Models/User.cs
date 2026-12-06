namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// User - Superclass (سوپرکلاس)
    /// نماینده جدول User در دیتابیس
    /// </summary>
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}