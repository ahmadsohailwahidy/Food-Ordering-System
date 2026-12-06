namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// Menu - منو
    /// </summary>
    public class Menu
    {
        public int MenuId { get; set; }
        public int RestaurantId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }

        // Navigation property
        public Restaurant? Restaurant { get; set; }
    }
}