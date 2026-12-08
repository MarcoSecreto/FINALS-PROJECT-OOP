
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireDashboardService
    {
        private ConcessionaireOrderService orderQueue;
        private OrderService orderService;
        private PickupDeadlineService deadlineService;

        public ConcessionaireDashboardService()
        {
            orderQueue = new ConcessionaireOrderService();
            orderService = new OrderService();
            deadlineService = new PickupDeadlineService();
        }

        // Display the Concessionaire dashboard
        public void RunDashboard(int storeID)
        {
            bool running = true;

            while (running)
            {
                deadlineService.UpdateExpiredOrders();

                Console.WriteLine("\n===== CONCESSIONAIRE DASHBOARD =====");
                Console.WriteLine("[1] Incoming Orders");
                Console.WriteLine("[2] View Pending Orders");
                Console.WriteLine("[3] Mark Order Ready for Pickup");
                Console.WriteLine("[0] Logout");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        HandleIncomingOrders(storeID);
                        break;

                    case "2":
                        DisplayPendingOrders(storeID);
                        break;

                    case "3":
                        HandleMarkReadyForPickup(storeID);
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Logging out...");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        // Handle the incoming-order queue
        private void HandleIncomingOrders(int storeID)
        {
            bool viewingQueue = true;

            while (viewingQueue)
            {
                Order order = orderQueue.GetNextIncomingOrder(storeID);

                Console.WriteLine("\n===== INCOMING ORDER =====");

                if (order == null)
                {
                    Console.WriteLine("No incoming orders.");
                    return;
                }

                orderService.DisplayOrder(order.OrderID);

                Console.WriteLine("\n[1] Accept Order");
                Console.WriteLine("[2] Reject Order");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an action: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        orderQueue.AcceptOrder(order.OrderID, storeID);
                        break;

                    case "2":
                        orderQueue.RejectOrder(order.OrderID, storeID);
                        break;

                    case "0":
                        viewingQueue = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        // Display accepted orders waiting to be prepared
        private void DisplayPendingOrders(int storeID)
        {
            List<Order> orders = orderService.GetOrdersByStoreID(storeID);

            Console.WriteLine("\n========== PENDING ORDERS ==========");

            bool found = false;

            foreach (Order order in orders)
            {
                if (order.OrderStatus == "Accepted")
                {
                    found = true;

                    Console.WriteLine("--------------------------------");
                    Console.WriteLine("Order ID: " + order.OrderID);
                    Console.WriteLine("Customer ID: " + order.UserID);
                    Console.WriteLine("Order Date: " + order.OrderDate);
                    Console.WriteLine("Total: PHP " +
                        order.TotalAmount.ToString("F2"));
                    Console.WriteLine("Status: " + order.OrderStatus);
                }
            }

            if (!found)
            {
                Console.WriteLine("No accepted orders to prepare.");
            }

            Console.WriteLine("--------------------------------");
        }

        // Mark an accepted order as ready for pickup
        private void HandleMarkReadyForPickup(int storeID)
        {
            List<Order> orders = orderService.GetOrdersByStoreID(storeID);

            Console.WriteLine("\n===== ACCEPTED ORDERS =====");

            bool found = false;

            foreach (Order order in orders)
            {
                if (order.OrderStatus == "Accepted")
                {
                    found = true;

                    Console.WriteLine(
                        "Order ID: " + order.OrderID +
                        " | Customer ID: " + order.UserID +
                        " | Total: PHP " +
                        order.TotalAmount.ToString("F2")
                    );
                }
            }

            if (!found)
            {
                Console.WriteLine("No accepted orders available.");
                return;
            }

            Console.Write("\nEnter the Order ID to mark as ready: ");

            int orderID;

            if (!int.TryParse(Console.ReadLine(), out orderID))
            {
                Console.WriteLine("Invalid Order ID.");
                return;
            }

            // Pass the store ID to verify ownership
            orderService.MarkOrderReadyForPickup(
                orderID, storeID, 10
            );
        }
    }
}
