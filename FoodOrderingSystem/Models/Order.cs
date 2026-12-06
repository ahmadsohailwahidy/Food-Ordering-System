namespace FoodOrderingSystem.Models
{
    /// <summary>
    /// Order - سفارش
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }
        public int? DeliveryPersonId { get; set; }
        public DateTime OrderDate { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; }
        public DateTime? EstimatedDeliveryTime { get; set; }

        // Navigation properties
        public Customer? Customer { get; set; }
        public Restaurant? Restaurant { get; set; }
        public DeliveryPerson? DeliveryPerson { get; set; }
    }
}
/*
### **قدم 10: بررسی ساختار Models**

حالا باید در **Solution Explorer** تو پوشه **Models** این فایل‌ها رو ببینی:
```
📁 Models
├── 📄 Customer.cs
├── 📄 DeliveryPerson.cs
├── 📄 ErrorViewModel.cs (از قبل بود)
├── 📄 FoodItem.cs
├── 📄 Menu.cs
├── 📄 Order.cs
├── 📄 Restaurant.cs
├── 📄 RestaurantOwner.cs
└── 📄 User.cs
*/