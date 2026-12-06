namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// Restaurant - رستوران
    /// </summary>
    public class Restaurant
    {
        public int RestaurantId { get; set; }
        public int OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string? CuisineType { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public RestaurantOwner? Owner { get; set; }
    }
}