
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class CustomerDashboardService
    {
        private OrderService orderService;
        private CustomerOrderService customerOrderService;
        private CustomerOrderingService customerOrderingService;
        private NotificationService notificationService;

        public CustomerDashboardService()
        {
            orderService = new OrderService();
            customerOrderService = new CustomerOrderService();
            customerOrderingService = new CustomerOrderingService();
            notificationService = new NotificationService();
        }

        public void RunDashboard(int userID)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("\n========== CUSTOMER DASHBOARD ==========");
                Console.WriteLine("[1] Place Order");
                Console.WriteLine("[2] Notifications");
                Console.WriteLine("[0] Logout");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        customerOrderingService.PlaceOrder(userID);
                        Pause();
                        break;

                    case "2":
                        HandleNotifications(userID);
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("Logging out...");
                        Pause();
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Pause();
                        break;
                }
            }
        }

        // Display the Notifications submenu.
        private void HandleNotifications(int userID)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("\n========== NOTIFICATIONS ==========");
                Console.WriteLine("[1] Current Orders");
                Console.WriteLine("[2] Past Orders");
                Console.WriteLine("[3] View Messages");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        HandleCurrentOrders(userID);
                        Pause();
                        break;

                    case "2":
                        orderService.DisplayPastOrders(userID);
                        Pause();
                        break;

                    case "3":
                        HandleNotificationMessages(userID);
                        Pause();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Pause();
                        break;
                }
            }
        }

        // Display current orders and allow receipt confirmation.
        private void HandleCurrentOrders(int userID)
        {
            Console.Clear();

            // Retrieve the customer's current orders.
            List<Order> currentOrders =
                orderService.GetCurrentOrders(userID);

            // Display all current orders only once.
            orderService.DisplayCurrentOrders(userID);

            // Check if at least one order is ready for pickup.
            bool hasReadyOrders = false;

            foreach (Order order in currentOrders)
            {
                if (order.OrderStatus == "ReadyForPickup")
                {
                    hasReadyOrders = true;
                    break;
                }
            }

            // Only ask for an Order ID when an order is ready.
            if (hasReadyOrders)
            {
                Console.Write(
                    "\nEnter Order ID to confirm receipt (0 to return): "
                );

                int orderID;

                if (!int.TryParse(Console.ReadLine(), out orderID))
                {
                    Console.WriteLine("Invalid Order ID.");
                    return;
                }

                if (orderID == 0)
                {
                    return;
                }

                customerOrderService.ConfirmOrderReceived(
                    orderID, userID
                );
            }
        }

        // Display and manage notification messages.
        private void HandleNotificationMessages(int userID)
        {
            notificationService.DisplayNotifications(userID);

            Console.Write(
                "\nEnter Notification ID to mark as read (0 to return): "
            );

            int notificationID;

            if (!int.TryParse(
                Console.ReadLine(), out notificationID))
            {
                Console.WriteLine("Invalid Notification ID.");
                return;
            }

            if (notificationID == 0)
            {
                return;
            }

            notificationService.MarkAsRead(
                notificationID, userID
            );
        }

        // Wait for the user before clearing the console.
        private void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
