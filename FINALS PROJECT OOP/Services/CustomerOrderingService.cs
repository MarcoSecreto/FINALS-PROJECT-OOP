
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class CustomerOrderingService
    {
        private StoreService storeService;
        private MenuService menuService;
        private OrderService orderService;

        public CustomerOrderingService()
        {
            storeService = new StoreService();
            menuService = new MenuService();
            orderService = new OrderService();
        }

        // Main method for placing an order
        public void PlaceOrder(int userID)
        {
            List<Store> stores = storeService.LoadStores();

            Console.WriteLine("\n========== AVAILABLE FOOD STORES ==========");

            bool hasOpenStore = false;

            foreach (Store store in stores)
            {
                if (store.StoreStatus == "Open")
                {
                    hasOpenStore = true;

                    Console.WriteLine(
                        store.StoreID + ". " + store.StoreName
                    );
                }
            }

            if (!hasOpenStore)
            {
                Console.WriteLine("There are no open stores.");
                return;
            }

            Console.Write("\nEnter Store ID: ");

            int storeID;

            if (!int.TryParse(Console.ReadLine(), out storeID))
            {
                Console.WriteLine("Invalid Store ID.");
                return;
            }

            Store selectedStore = null;

            foreach (Store store in stores)
            {
                if (store.StoreID == storeID &&
                    store.StoreStatus == "Open")
                {
                    selectedStore = store;
                    break;
                }
            }

            if (selectedStore == null)
            {
                Console.WriteLine("Store not found or currently closed.");
                return;
            }

            // Load the selected store's menu
            List<MenuItem> menuItems = menuService.LoadMenu(storeID);

            Console.WriteLine(
                "\n========== " + selectedStore.StoreName + " MENU =========="
            );

            bool hasAvailableItems = false;

            foreach (MenuItem item in menuItems)
            {
                if (item.CheckAvailability())
                {
                    hasAvailableItems = true;

                    Console.WriteLine("--------------------------------");
                    Console.WriteLine("Item ID: " + item.ItemID);
                    Console.WriteLine("Name: " + item.ItemName);
                    Console.WriteLine("Description: " + item.Description);
                    Console.WriteLine("Price: PHP " +
                        item.Price.ToString("F2"));
                    Console.WriteLine("Stock: " + item.Stock);
                }
            }

            if (!hasAvailableItems)
            {
                Console.WriteLine("No available food items.");
                return;
            }

            // Temporarily store the customer's selections
            List<MenuItem> selectedItems = new List<MenuItem>();
            List<int> quantities = new List<int>();

            double totalAmount = 0;
            bool selectingItems = true;

            while (selectingItems)
            {
                Console.Write("\nEnter Item ID (0 to finish): ");

                int itemID;

                if (!int.TryParse(Console.ReadLine(), out itemID))
                {
                    Console.WriteLine("Invalid Item ID.");
                    continue;
                }

                if (itemID == 0)
                {
                    if (selectedItems.Count == 0)
                    {
                        Console.WriteLine("Please select at least one item.");
                        continue;
                    }

                    selectingItems = false;
                    break;
                }

                MenuItem selectedItem = null;

                foreach (MenuItem item in menuItems)
                {
                    if (item.ItemID == itemID)
                    {
                        selectedItem = item;
                        break;
                    }
                }

                if (selectedItem == null ||
                    !selectedItem.CheckAvailability())
                {
                    Console.WriteLine("Item not found or unavailable.");
                    continue;
                }

                // Prevent selecting the same item multiple times
                bool alreadySelected = false;

                foreach (MenuItem item in selectedItems)
                {
                    if (item.ItemID == itemID)
                    {
                        alreadySelected = true;
                        break;
                    }
                }

                if (alreadySelected)
                {
                    Console.WriteLine(
                        "You have already selected this item. " +
                        "Please choose another item."
                    );

                    continue;
                }

                Console.Write("Enter Quantity: ");

                int quantity;

                if (!int.TryParse(Console.ReadLine(), out quantity) ||
                    quantity <= 0)
                {
                    Console.WriteLine("Invalid quantity.");
                    continue;
                }

                if (quantity > selectedItem.Stock)
                {
                    Console.WriteLine(
                        "Not enough stock. Available: " +
                        selectedItem.Stock
                    );

                    continue;
                }

                selectedItems.Add(selectedItem);
                quantities.Add(quantity);

                double subtotal = selectedItem.Price * quantity;
                totalAmount += subtotal;

                Console.WriteLine(
                    selectedItem.ItemName + " added to your order."
                );
            }

            // Choose payment method
            Console.WriteLine("\n========== PAYMENT METHOD ==========");
            Console.WriteLine("[1] Cash");
            Console.WriteLine("[2] GCash");
            Console.Write("Choose payment method: ");

            string paymentChoice = Console.ReadLine() ?? "";

            string paymentMethod;
            string paymentReferenceNumber = "";

            if (paymentChoice == "1")
            {
                paymentMethod = "Cash";
            }
            else if (paymentChoice == "2")
            {
                paymentMethod = "GCash";

                Console.Write("Enter GCash Reference Number: ");
                paymentReferenceNumber = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(paymentReferenceNumber))
                {
                    Console.WriteLine(
                        "Reference number cannot be empty."
                    );

                    return;
                }
            }
            else
            {
                Console.WriteLine("Invalid payment method.");
                return;
            }

            // Display order summary
            Console.WriteLine("\n========== ORDER SUMMARY ==========");

            for (int i = 0; i < selectedItems.Count; i++)
            {
                MenuItem item = selectedItems[i];

                double subtotal = item.Price * quantities[i];

                Console.WriteLine(
                    item.ItemName + " x " + quantities[i] +
                    " = PHP " + subtotal.ToString("F2")
                );
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Store: " + selectedStore.StoreName);
            Console.WriteLine("Payment: " + paymentMethod);
            Console.WriteLine("Total: PHP " + totalAmount.ToString("F2"));

            Console.Write("\nConfirm order? (Y/N): ");

            string confirmation = Console.ReadLine() ?? "";

            if (confirmation.ToUpper() != "Y")
            {
                Console.WriteLine("Order was not placed.");
                return;
            }

            // Create the main order
            Order newOrder = orderService.CreateOrder(
                userID,
                storeID,
                totalAmount,
                paymentMethod,
                paymentReferenceNumber
            );

            // Save each selected food item
            for (int i = 0; i < selectedItems.Count; i++)
            {
                MenuItem item = selectedItems[i];

                orderService.AddOrderItem(
                    newOrder.OrderID,
                    item.ItemID,
                    quantities[i],
                    item.Price
                );
            }

            Console.WriteLine("\nYour order has been placed!");
            Console.WriteLine("Order ID: " + newOrder.OrderID);
            Console.WriteLine("Please wait for the Concessionaire to respond.");
        }
    }
}
