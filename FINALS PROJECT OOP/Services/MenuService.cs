
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class MenuService
    {
        private FileManager fileManager;

        // Constructor
        public MenuService()
        {
            fileManager = new FileManager();
        }

        // Load menu items belonging to a specific store
        public List<MenuItem> LoadMenu(int storeID)
        {
            List<MenuItem> menuItems = new List<MenuItem>();

            string[] records = fileManager.ReadStoreMenu(storeID);

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                // Expected format: 6 fields
                if (data.Length != 6)
                {
                    continue;
                }

                int itemID;
                double price;
                int stock;
                bool availability;

                if (!int.TryParse(data[0], out itemID) ||
                    !double.TryParse(data[3], out price) ||
                    !int.TryParse(data[4], out stock) ||
                    !bool.TryParse(data[5], out availability))
                {
                    continue;
                }

                string itemName = data[1];
                string description = data[2];

                MenuItem item = new MenuItem(
                    itemID,
                    itemName,
                    description,
                    price,
                    stock,
                    availability
                );

                menuItems.Add(item);
            }

            return menuItems;
        }

        // Display a store's menu
        public void DisplayMenu(int storeID)
        {
            List<MenuItem> menuItems = LoadMenu(storeID);

            Console.WriteLine("\n===== STORE MENU =====");

            if (menuItems.Count == 0)
            {
                Console.WriteLine("No menu items available.");
                return;
            }

            foreach (MenuItem item in menuItems)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Item ID: " + item.ItemID);
                Console.WriteLine("Name: " + item.ItemName);
                Console.WriteLine("Description: " + item.Description);
                Console.WriteLine("Price: PHP " + item.Price.ToString("F2"));
                Console.WriteLine("Available: " +
                    (item.CheckAvailability() ? "Yes" : "No"));
            }

            Console.WriteLine("--------------------------------");
        }
    }
}
