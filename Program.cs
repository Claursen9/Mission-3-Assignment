using System;
using System.Collections.Generic;
using FoodBankInventory;

class Program
{
    // List to store all food items in inventory
    static List<FoodItem> inventory = new List<FoodItem>();

    static void Main(string[] args)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("  Food Bank Inventory System");
        Console.WriteLine("=================================");

        bool running = true;

        while (running)
        {
            DisplayMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddFoodItem();
                    break;
                case "2":
                    DeleteFoodItem();
                    break;
                case "3":
                    PrintInventory();
                    break;
                case "4":
                    running = false;
                    Console.WriteLine("\nThank you for using the Food Bank Inventory System. Goodbye!");
                    break;
                default:
                    Console.WriteLine("\nInvalid option. Please enter 1, 2, 3, or 4.");
                    break;
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n----- Main Menu -----");
        Console.WriteLine("1. Add Food Item");
        Console.WriteLine("2. Delete Food Item");
        Console.WriteLine("3. Print Current Inventory");
        Console.WriteLine("4. Exit Program");
        Console.Write("\nEnter your choice: ");
    }

    static void AddFoodItem()
    {
        Console.WriteLine("\n----- Add New Food Item -----");

        // Get name
        Console.Write("Enter food name: ");
        string name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Error: Name cannot be empty.");
            return;
        }

        // Get category
        Console.Write("Enter category (e.g., Canned Goods, Dairy, Produce, Grains, Meat, Beverages): ");
        string category = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(category))
        {
            Console.WriteLine("Error: Category cannot be empty.");
            return;
        }

        // Get quantity
        Console.Write("Enter quantity: ");
        int quantity;
        if (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
        {
            Console.WriteLine("Error: Please enter a valid positive number for quantity.");
            return;
        }

        // Get expiration date
        Console.Write("Enter expiration date (MM/DD/YYYY): ");
        DateTime expirationDate;
        if (!DateTime.TryParse(Console.ReadLine(), out expirationDate))
        {
            Console.WriteLine("Error: Please enter a valid date in MM/DD/YYYY format.");
            return;
        }

        // Create new food item using constructor and add to inventory
        FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
        inventory.Add(newItem);

        Console.WriteLine($"\nSuccess! '{name}' has been added to the inventory.");
    }

    static void DeleteFoodItem()
    {
        Console.WriteLine("\n----- Delete Food Item -----");

        if (inventory.Count == 0)
        {
            Console.WriteLine("The inventory is empty. Nothing to delete.");
            return;
        }

        // Display items with numbers for selection
        Console.WriteLine("Current inventory:");
        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {inventory[i].Name}");
        }

        Console.Write("\nEnter the number of the item to delete (or 0 to cancel): ");
        int selection;
        if (!int.TryParse(Console.ReadLine(), out selection))
        {
            Console.WriteLine("Error: Please enter a valid number.");
            return;
        }

        if (selection == 0)
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        if (selection < 1 || selection > inventory.Count)
        {
            Console.WriteLine("Error: Invalid selection. Please choose a number from the list.");
            return;
        }

        string deletedName = inventory[selection - 1].Name;
        inventory.RemoveAt(selection - 1);
        Console.WriteLine($"\nSuccess! '{deletedName}' has been removed from the inventory.");
    }

    static void PrintInventory()
    {
        Console.WriteLine("\n----- Current Inventory -----");

        if (inventory.Count == 0)
        {
            Console.WriteLine("The inventory is empty.");
            return;
        }

        Console.WriteLine($"Total items: {inventory.Count}\n");
        Console.WriteLine("----------------------------------------------------------------------");

        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {inventory[i]}");
        }

        Console.WriteLine("----------------------------------------------------------------------");

        // Show count of expired items as a warning
        int expiredCount = 0;
        foreach (FoodItem item in inventory)
        {
            if (item.IsExpired())
            {
                expiredCount++;
            }
        }

        if (expiredCount > 0)
        {
            Console.WriteLine($"\nWARNING: {expiredCount} item(s) are expired and should be removed!");
        }
    }
}
