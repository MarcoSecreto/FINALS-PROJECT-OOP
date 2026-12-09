
using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireReportService
    {
        private FileManager fileManager;
        private MenuService menuService;

        public ConcessionaireReportService()
        {
            fileManager = new FileManager();
            menuService = new MenuService();
        }

        // Display the store's sales report.
        public void DisplaySalesReport(int storeID)
        {
            string[] orders = fileManager.ReadFile("Orders.txt");

            int totalOrders = 0;
            double totalSales = 0;

            foreach (string record in orders)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedStoreID;

                if (!int.TryParse(data[2], out savedStoreID))
                {
                    continue;
                }

                // Only include this Concessionaire's store.
                if (savedStoreID != storeID)
                {
                    continue;
                }

                // Only count completed orders.
                if (data[5] != "Received")
                {
                    continue;
                }

                double amount;

                if (!double.TryParse(
                    data[4],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out amount))
                {
                    continue;
                }

                totalOrders++;
                totalSales += amount;
            }

            Console.WriteLine("\n========== SALES REPORT ==========");
            Console.WriteLine("Total Completed Orders: " + totalOrders);
            Console.WriteLine(
                "Total Sales: PHP " +
                totalSales.ToString("F2", CultureInfo.InvariantCulture)
            );
            Console.WriteLine("=================================");
        }

        // Display the best-selling food items.
        public void DisplayBestSellingItems(int storeID)
        {
            string[] orders = fileManager.ReadFile("Orders.txt");
            string[] orderItems = fileManager.ReadFile("OrderItems.txt");

            List<MenuItem> menuItems = menuService.LoadMenu(storeID);

            Dictionary<int, int> itemSales =
                new Dictionary<int, int>();

            // Find completed orders belonging to this store.
            List<int> completedOrderIDs = new List<int>();

            foreach (string record in orders)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedStoreID;
                int orderID;

                if (!int.TryParse(data[2], out savedStoreID) ||
                    !int.TryParse(data[0], out orderID))
                {
                    continue;
                }

                if (savedStoreID == storeID &&
                    data[5] == "Received")
                {
                    completedOrderIDs.Add(orderID);
                }
            }

            // Count the quantities sold for each food item.
            foreach (string record in orderItems)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int orderID;
                int itemID;
                int quantity;

                if (!int.TryParse(data[1], out orderID) ||
                    !int.TryParse(data[2], out itemID) ||
                    !int.TryParse(data[3], out quantity))
                {
                    continue;
                }

                if (!completedOrderIDs.Contains(orderID))
                {
                    continue;
                }

                if (itemSales.ContainsKey(itemID))
                {
                    itemSales[itemID] += quantity;
                }
                else
                {
                    itemSales.Add(itemID, quantity);
                }
            }

            Console.WriteLine("\n========== BEST-SELLING ITEMS ==========");

            if (itemSales.Count == 0)
            {
                Console.WriteLine("There are no completed item sales yet.");
                return;
            }

            foreach (KeyValuePair<int, int> item in itemSales)
            {
                string itemName = "Item ID: " + item.Key;

                foreach (MenuItem menuItem in menuItems)
                {
                    if (menuItem.ItemID == item.Key)
                    {
                        itemName = menuItem.ItemName;
                        break;
                    }
                }

                Console.WriteLine(
                    itemName + " - " + item.Value + " sold"
                );
            }

            Console.WriteLine("=======================================");
        }
    }
}
