
using System;

namespace FINALS_PROJECT_OOP.Services
{
    public class CustomerDashboardService
    {
        private OrderService orderService;
        private CustomerOrderService customerOrderService;
        private CustomerOrderingService customerOrderingService;

        public CustomerDashboardService()
        {
            orderService = new OrderService();
            customerOrderService = new CustomerOrderService();
            customerOrderingService = new CustomerOrderingService();
        }

        // Display the Student or Faculty dashboard
        public void RunDashboard(int userID)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========== CUSTOMER DASHBOARD ==========");
                Console.WriteLine("[1] Place Order");
                Console.WriteLine("[2] View Current Orders");
                Console.WriteLine("[3] View Orders Ready for Pickup");
                Console.WriteLine("[4] Confirm Order Received");
                Console.WriteLine("[5] View Past Orders");
                Console.WriteLine("[0] Logout");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        customerOrderingService.PlaceOrder(userID);
                        break;

                    case "2":
                        orderService.DisplayCurrentOrders(userID);
                        break;

                    case "3":
                        customerOrderService.DisplayReadyOrders(userID);
                        break;

                    case "4":
                        HandleConfirmOrderReceived(userID);
                        break;

                    case "5":
                        orderService.DisplayPastOrders(userID);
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

        // Ask the customer which order they want to confirm
        private void HandleConfirmOrderReceived(int userID)
        {
            customerOrderService.DisplayReadyOrders(userID);

            Console.Write("\nEnter the Order ID you received: ");

            int orderID;

            if (!int.TryParse(Console.ReadLine(), out orderID))
            {
                Console.WriteLine("Invalid Order ID.");
                return;
            }

            customerOrderService.ConfirmOrderReceived(orderID, userID);
        }
    }
}
