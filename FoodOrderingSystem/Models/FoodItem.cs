namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// FoodItem - آیتم غذا
    /// </summary>
    public class FoodItem
    {
        public int FoodId { get; set; }
        public int MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public int PreparationTime { get; set; }
        public int StockQuantity { get; set; }

        // Navigation property
        public Menu? Menu { get; set; }
    }
}