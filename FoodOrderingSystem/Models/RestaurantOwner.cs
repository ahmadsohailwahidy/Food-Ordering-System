namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// RestaurantOwner - Subclass of User
    /// صاحب رستوران (زیرکلاس از User)
    /// </summary>
    public class RestaurantOwner
    {
        public int UserId { get; set; }
        public string BusinessLicense { get; set; } = string.Empty;
        public string VerificationStatus { get; set; } = "Pending";

        // Navigation property
        public User? User { get; set; }
    }
}