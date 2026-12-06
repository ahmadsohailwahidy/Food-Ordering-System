namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// DeliveryPerson - Subclass of User
    /// پیک موتوری (زیرکلاس از User)
    /// </summary>
    public class DeliveryPerson
    {
        public int UserId { get; set; }
        public string VehicleType { get; set; } = string.Empty;
        public string AvailabilityStatus { get; set; } = "Offline";
        public decimal Rating { get; set; }
        public int TotalDeliveries { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}