using System;

namespace FoodBankInventory
{
    public class FoodItem
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }

        // Constructor to set all food item information
        public FoodItem(string name, string category, int quantity, DateTime expirationDate)
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            ExpirationDate = expirationDate;
        }

        // Check if the item is expired
        public bool IsExpired()
        {
            return DateTime.Now > ExpirationDate;
        }

        // Display food item information
        public override string ToString()
        {
            string status = IsExpired() ? " [EXPIRED]" : "";
            return $"{Name} | Category: {Category} | Qty: {Quantity} | Expires: {ExpirationDate:MM/dd/yyyy}{status}";
        }
    }
}
