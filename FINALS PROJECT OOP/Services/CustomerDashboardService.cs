
using System;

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
                Console.WriteLine("\n========== CUSTOMER DASHBOARD ==========");
                Console.WriteLine("[1] Place Order");
                Console.WriteLine("[2] View Current Orders");
                Console.WriteLine("[3] View Orders Ready for Pickup");
                Console.WriteLine("[4] Confirm Order Received");
                Console.WriteLine("[5] View Past Orders");
                Console.WriteLine("[6] Notifications");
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

                    case "6":
                        HandleNotifications(userID);
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("Logging out...");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void HandleConfirmOrderReceived(int userID)
        {
            customerOrderService.DisplayReadyOrders(userID);

            Console.Write("\nEnter Order ID to confirm receipt (0 to return): ");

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

            customerOrderService.ConfirmOrderReceived(orderID, userID);
        }

        private void HandleNotifications(int userID)
        {
            notificationService.DisplayNotifications(userID);

            Console.Write("\nEnter Notification ID to mark as read (0 to return): ");

            int notificationID;

            if (!int.TryParse(Console.ReadLine(), out notificationID))
            {
                Console.WriteLine("Invalid Notification ID.");
                return;
            }

            if (notificationID == 0)
            {
                return;
            }

            notificationService.MarkAsRead(notificationID, userID);
        }
    }
}
