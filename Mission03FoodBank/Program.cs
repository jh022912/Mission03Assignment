// Jacob Harrison – Section 004
// Mission 03: Food Bank Inventory System

using Mission03FoodBank;

// List to store all food items in the inventory
List<FoodItem> inventory = new List<FoodItem>();

// Controls whether the program keeps running
bool running = true;

// Main menu loop (runs until user chooses to exit)
while (running)
{
    // Display menu options
    Console.WriteLine("1. Add food item");
    Console.WriteLine("2. Delete food item");
    Console.WriteLine("3. Print inventory");
    Console.WriteLine("4. Exit");

    // Get user menu choice
    Console.Write("Choose an option: ");
    string choice = Console.ReadLine() ?? "";

    // OPTION 1: Add a food item
    if (choice == "1")
    {
        // Get food name
        Console.Write("Enter food item name: ");
        string name = Console.ReadLine() ?? "";

        // Get food category
        Console.Write("Enter category: ");
        string category = Console.ReadLine() ?? "";

        // Get quantity (validated input)
        int quantity;
        bool validQuantity;

        do
        {
            Console.Write("Enter quantity: ");
            validQuantity = int.TryParse(Console.ReadLine(), out quantity) && quantity >= 0;

            if (!validQuantity)
            {
                Console.WriteLine("Invalid quantity. Enter a non-negative number.");
            }
        } while (!validQuantity);

        // Get expiration date (validated input)
        DateTime expirationDate;
        bool validDate;

        do
        {
            Console.Write("Enter expiration date (MM/DD/YYYY): ");
            validDate = DateTime.TryParse(Console.ReadLine(), out expirationDate);

            if (!validDate)
            {
                Console.WriteLine("Invalid date format. Please try again.");
            }
        } while (!validDate);

        // Create new FoodItem and add it to inventory
        FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
        inventory.Add(newItem);

        Console.WriteLine("Item added!");
        Console.WriteLine();
    }

    // OPTION 2: Delete a food item
    else if (choice == "2")
    {
        // Check if inventory is empty
        if (inventory.Count == 0)
        {
            Console.WriteLine("Inventory is empty. Nothing to delete.");
            Console.WriteLine();
        }
        else
        {
            // Display inventory with numbered list
            Console.WriteLine("Current Inventory:");
            for (int i = 0; i < inventory.Count; i++)
            {
                FoodItem item = inventory[i];
                Console.WriteLine($"{i + 1}) {item.Name} | {item.Category} | Qty: {item.Quantity} | Expires: {item.ExpirationDate:MM/dd/yyyy}");
            }

            // Ask user which item to delete
            int selection;
            bool validSelection;

            do
            {
                Console.Write("Enter the number of the item to delete (0 to cancel): ");
                validSelection = int.TryParse(Console.ReadLine(), out selection);

                if (!validSelection || selection < 0 || selection > inventory.Count)
                {
                    Console.WriteLine("Invalid selection. Try again.");
                    validSelection = false;
                }
            } while (!validSelection);

            // Handle deletion or cancellation
            if (selection == 0)
            {
                Console.WriteLine("Delete canceled.");
            }
            else
            {
                int indexToRemove = selection - 1;
                FoodItem removed = inventory[indexToRemove];
                inventory.RemoveAt(indexToRemove);
                Console.WriteLine($"Deleted: {removed.Name}");
            }

            Console.WriteLine();
        }
    }

    // OPTION 3: Print inventory
    else if (choice == "3")
    {
        // Check if inventory is empty
        if (inventory.Count == 0)
        {
            Console.WriteLine("Inventory is empty.");
        }
        else
        {
            // Print all food items
            Console.WriteLine("Current Inventory:");
            for (int i = 0; i < inventory.Count; i++)
            {
                FoodItem item = inventory[i];
                Console.WriteLine($"{i + 1}) {item.Name} | {item.Category} | Qty: {item.Quantity} | Expires: {item.ExpirationDate:MM/dd/yyyy}");
            }
        }

        Console.WriteLine();
    }

    // OPTION 4: Exit program
    else if (choice == "4")
    {
        Console.WriteLine("Goodbye!");
        running = false;
    }

    // Handle invalid menu input
    else
    {
        Console.WriteLine("Invalid option. Try again.");
        Console.WriteLine();
    }
}
