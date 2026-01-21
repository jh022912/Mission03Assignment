// Represents a single food item in the food bank inventory
namespace Mission03FoodBank;

public class FoodItem
{
    // Name of the food item (ex: "Apples")
    public string Name { get; set; }

    // Category the food belongs to (ex: "Produce", "Canned Goods")
    public string Category { get; set; }

    // Quantity of this food item available
    public int Quantity { get; set; }

    // Expiration date of the food item
    public DateTime ExpirationDate { get; set; }

    // Constructor used to create a new food item
    // Requires all necessary information at creation
    public FoodItem(string name, string category, int quantity, DateTime expirationDate)
    {
        Name = name;
        Category = category;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }
}