// See https://aka.ms/new-console-template for more information

using Mission03FoodBank;

List<FoodItem> inventory = new List<FoodItem>();
bool running = true;

while (running)
{
    Console.WriteLine("1. Add food item");
    Console.WriteLine("2. Delete food item");
    Console.WriteLine("3. Print inventory");
    Console.WriteLine("4. Exit");

    Console.Write("Choose an option: ");
    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        Console.Write("Enter food item name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter category: ");
        string category = Console.ReadLine() ?? "";

        Console.Write("Enter quantity: ");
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


        // Better date handling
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

        FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
        inventory.Add(newItem);

        Console.WriteLine("Item added!");
        Console.WriteLine();
    }
    else if (choice == "2")
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Inventory is empty. Nothing to delete.");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Current Inventory:");
            for (int i = 0; i < inventory.Count; i++)
            {
                FoodItem item = inventory[i];
                Console.WriteLine($"{i + 1}) {item.Name} | {item.Category} | Qty: {item.Quantity} | Expires: {item.ExpirationDate:MM/dd/yyyy}");
            }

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

    else if (choice == "3")
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Inventory is empty.");
        }
        else
        {
            Console.WriteLine("Current Inventory:");
            for (int i = 0; i < inventory.Count; i++)
            {
                FoodItem item = inventory[i];
                Console.WriteLine($"{i + 1}) {item.Name} | {item.Category} | Qty: {item.Quantity} | Expires: {item.ExpirationDate:MM/dd/yyyy}");
            }
        }

        Console.WriteLine();
    }
    else if (choice == "4")
    {
        Console.WriteLine("Goodbye!");
        running = false;
    }

    else
    {
        Console.WriteLine("Invalid option. Try again.");
        Console.WriteLine();
    }
}
