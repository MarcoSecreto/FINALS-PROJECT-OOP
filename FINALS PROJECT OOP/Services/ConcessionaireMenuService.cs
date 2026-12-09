
using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireMenuService
    {
        private FileManager fileManager;
        private MenuService menuService;

        public ConcessionaireMenuService()
        {
            fileManager = new FileManager();
            menuService = new MenuService();
        }

        // Display the menu belonging to the Concessionaire's store.
        public void DisplayMenu(int storeID)
        {
            menuService.DisplayMenu(storeID);
        }

        // Generate a new menu item ID.
        private int GenerateItemID(int storeID)
        {
            List<MenuItem> items = menuService.LoadMenu(storeID);

            int highestID = 0;

            // Check existing menu items.
            foreach (MenuItem item in items)
            {
                if (item.ItemID > highestID)
                {
                    highestID = item.ItemID;
                }
            }

            // Find historical item IDs used by this store.
            string[] orderRecords = fileManager.ReadFile("Orders.txt");
            string[] orderItemRecords = fileManager.ReadFile("OrderItems.txt");

            List<int> storeOrderIDs = new List<int>();

            foreach (string record in orderRecords)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedOrderID;
                int savedStoreID;

                if (int.TryParse(data[0], out savedOrderID) &&
                    int.TryParse(data[2], out savedStoreID) &&
                    savedStoreID == storeID)
                {
                    storeOrderIDs.Add(savedOrderID);
                }
            }

            foreach (string record in orderItemRecords)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int savedOrderID;
                int savedItemID;

                if (int.TryParse(data[1], out savedOrderID) &&
                    int.TryParse(data[2], out savedItemID))
                {
                    if (storeOrderIDs.Contains(savedOrderID) &&
                        savedItemID > highestID)
                    {
                        highestID = savedItemID;
                    }
                }
            }

            return highestID + 1;
        }

        // Add a new food item to the store's menu.
        public void AddMenuItem(int storeID)
        {
            Console.WriteLine("\n========== ADD MENU ITEM ==========");

            Console.Write("Food Item Name: ");
            string itemName = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(itemName) ||
                itemName.Contains("|"))
            {
                Console.WriteLine("Invalid food item name.");
                return;
            }

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            if (description.Contains("|"))
            {
                Console.WriteLine(
                    "Description cannot contain the | character."
                );
                return;
            }

            Console.Write("Price: ");

            double price;

            if (!double.TryParse(
                Console.ReadLine(),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out price) || price <= 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Console.Write("Available Stock: ");

            int stock;

            if (!int.TryParse(Console.ReadLine(), out stock) ||
                stock < 0)
            {
                Console.WriteLine("Invalid stock quantity.");
                return;
            }

            Console.Write("Is this item available? (Y/N): ");

            string availabilityInput =
                (Console.ReadLine() ?? "").Trim().ToUpper();

            if (availabilityInput != "Y" &&
                availabilityInput != "N")
            {
                Console.WriteLine("Please enter Y or N.");
                return;
            }

            bool availability = availabilityInput == "Y";

            int itemID = GenerateItemID(storeID);

            string record =
                itemID + "|" +
                itemName + "|" +
                description + "|" +
                price.ToString(
                    CultureInfo.InvariantCulture) + "|" +
                stock + "|" +
                availability.ToString().ToLower();

            string[] existingRecords =
                fileManager.ReadStoreMenu(storeID);

            List<string> updatedRecords =
                new List<string>(existingRecords);

            updatedRecords.Add(record);

            fileManager.WriteStoreMenu(
                storeID,
                updatedRecords.ToArray()
            );

            Console.WriteLine("Menu item added successfully!");
            Console.WriteLine("New Item ID: " + itemID);
        }

        // Update the availability of an existing food item.
        public void UpdateItemAvailability(int storeID)
        {
            DisplayMenu(storeID);

            Console.Write("\nEnter Item ID: ");

            int itemID;

            if (!int.TryParse(Console.ReadLine(), out itemID))
            {
                Console.WriteLine("Invalid Item ID.");
                return;
            }

            string[] records = fileManager.ReadStoreMenu(storeID);

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int savedItemID;

                if (!int.TryParse(data[0], out savedItemID))
                {
                    continue;
                }

                if (savedItemID == itemID)
                {
                    Console.WriteLine(
                        "Current Availability: " + data[5]
                    );

                    Console.Write("Set availability (Y/N): ");

                    string choice =
                        (Console.ReadLine() ?? "").Trim().ToUpper();

                    if (choice != "Y" && choice != "N")
                    {
                        Console.WriteLine("Please enter Y or N.");
                        return;
                    }

                    data[5] = choice == "Y" ? "true" : "false";

                    records[i] = string.Join("|", data);

                    fileManager.WriteStoreMenu(storeID, records);

                    Console.WriteLine(
                        "Item availability updated successfully!"
                    );

                    return;
                }
            }

            Console.WriteLine("Menu item not found.");
        }

        // Remove a food item from the store's menu.
        public void RemoveMenuItem(int storeID)
        {
            DisplayMenu(storeID);

            Console.Write("\nEnter Item ID to remove: ");

            int itemID;

            if (!int.TryParse(Console.ReadLine(), out itemID))
            {
                Console.WriteLine("Invalid Item ID.");
                return;
            }

            string[] records = fileManager.ReadStoreMenu(storeID);

            List<string> updatedRecords = new List<string>();

            bool found = false;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    updatedRecords.Add(record);
                    continue;
                }

                int savedItemID;

                if (!int.TryParse(data[0], out savedItemID))
                {
                    updatedRecords.Add(record);
                    continue;
                }

                if (savedItemID == itemID)
                {
                    found = true;
                }
                else
                {
                    updatedRecords.Add(record);
                }
            }

            if (!found)
            {
                Console.WriteLine("Menu item not found.");
                return;
            }

            fileManager.WriteStoreMenu(
                storeID,
                updatedRecords.ToArray()
            );

            Console.WriteLine("Menu item removed successfully!");
        }
    }
}
