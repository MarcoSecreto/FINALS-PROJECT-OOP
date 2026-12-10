
using System;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireDashboardService
    {
        private ConcessionaireOrderService orderQueue;
        private OrderService orderService;
        private PickupDeadlineService deadlineService;
        private ConcessionairePaymentService paymentService;
        private ConcessionaireMenuService menuService;
        private ConcessionaireReportService reportService;

        // Constructor
        public ConcessionaireDashboardService()
        {
            orderQueue = new ConcessionaireOrderService();
            orderService = new OrderService();
            deadlineService = new PickupDeadlineService();
            paymentService = new ConcessionairePaymentService();
            menuService = new ConcessionaireMenuService();
            reportService = new ConcessionaireReportService();
        }

        // Main concessionaire dashboard
        public void RunDashboard(int storeID)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                deadlineService.UpdateExpiredOrders();

                Console.WriteLine("\n========== CONCESSIONAIRE DASHBOARD ==========");
                Console.WriteLine("[1] View Incoming Orders");
                Console.WriteLine("[2] View Pending Orders");
                Console.WriteLine("[3] Mark Order Ready for Pickup");
                Console.WriteLine("[4] Manage Payments");
                Console.WriteLine("[5] Manage Menu");
                Console.WriteLine("[6] Sales Reports and Statistics");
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
                        Pause();
                        break;

                    case "3":
                        HandleMarkReadyForPickup(storeID);
                        break;

                    case "4":
                        HandlePayments(storeID);
                        break;

                    case "5":
                        HandleMenuManagement(storeID);
                        break;

                    case "6":
                        HandleSalesReports(storeID);
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("Logging out...");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Pause();
                        break;
                }
            }
        }

        // Handle incoming orders
        private void HandleIncomingOrders(int storeID)
        {
            bool isViewing = true;

            while (isViewing)
            {
                Console.Clear();

                var incomingOrder =
                    orderQueue.GetNextIncomingOrder(storeID);

                orderQueue.DisplayNextIncomingOrder(storeID);

                if (incomingOrder == null)
                {
                    Console.WriteLine("\n[0] Return to Dashboard");
                    Console.Write("Choose an option: ");

                    string emptyChoice = Console.ReadLine() ?? "";

                    if (emptyChoice == "0")
                    {
                        isViewing = false;
                    }
                    else
                    {
                        Console.WriteLine("Invalid option.");
                        Pause();
                    }

                    continue;
                }

                Console.WriteLine("\n[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        orderQueue.AcceptOrder(
                            incomingOrder.OrderID, storeID);
                        Pause();
                        break;

                    case "2":
                        orderQueue.RejectOrder(
                            incomingOrder.OrderID, storeID);
                        Pause();
                        break;

                    case "0":
                        isViewing = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        // Display pending orders
        private void DisplayPendingOrders(int storeID)
        {
            var orders = orderService.GetOrdersByStoreID(storeID);

            Console.WriteLine("\n========== PENDING ORDERS ==========");

            bool found = false;

            foreach (var order in orders)
            {
                if (order.OrderStatus == "Accepted")
                {
                    found = true;

                    Console.WriteLine("--------------------------------");
                    Console.WriteLine("Order ID: " + order.OrderID);
                    Console.WriteLine("Total Amount: " + order.TotalAmount);
                    Console.WriteLine("Payment Method: " + order.PaymentMethod);
                    Console.WriteLine("Status: " + order.OrderStatus);
                }
            }

            if (!found)
            {
                Console.WriteLine("There are no pending orders.");
            }

            Console.WriteLine("--------------------------------");
        }

        // Mark an order as ready for pickup
        private void HandleMarkReadyForPickup(int storeID)
        {
            Console.Clear();

            DisplayPendingOrders(storeID);

            Console.Write("\nEnter Order ID to mark as ready (0 to return): ");

            int orderID;

            if (!int.TryParse(Console.ReadLine(), out orderID))
            {
                Console.WriteLine("Invalid Order ID.");
                Pause();
                return;
            }

            if (orderID == 0)
            {
                return;
            }

            int pickupMinutes = 10;

            orderService.MarkOrderReadyForPickup(
                orderID,
                storeID,
                pickupMinutes
            );

            Pause();
        }

        // Handle payment management
        private void HandlePayments(int storeID)
        {
            bool isManaging = true;

            while (isManaging)
            {
                Console.Clear();

                paymentService.DisplayPendingPayments(storeID);

                Console.WriteLine("\n========== PAYMENT MANAGEMENT ==========");
                Console.WriteLine("[1] Confirm Cash Payment");
                Console.WriteLine("[2] Verify GCash Payment");
                Console.WriteLine("[3] Reject GCash Payment");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                if (choice == "0")
                {
                    isManaging = false;
                    continue;
                }

                if (choice != "1" && choice != "2" && choice != "3")
                {
                    Console.WriteLine("Invalid option.");
                    Pause();
                    continue;
                }

                Console.Write("Enter Order ID: ");

                int orderID;

                if (!int.TryParse(Console.ReadLine(), out orderID))
                {
                    Console.WriteLine("Invalid Order ID.");
                    Pause();
                    continue;
                }

                if (choice == "1")
                {
                    paymentService.ConfirmCashPayment(orderID, storeID);
                }
                else if (choice == "2")
                {
                    paymentService.VerifyGcashPayment(orderID, storeID);
                }
                else if (choice == "3")
                {
                    paymentService.RejectGcashPayment(orderID, storeID);
                }

                Pause();
            }
        }

        // Handle menu management
        private void HandleMenuManagement(int storeID)
        {
            bool isManaging = true;

            while (isManaging)
            {
                Console.Clear();

                Console.WriteLine("\n========== MENU MANAGEMENT ==========");
                Console.WriteLine("[1] View Menu");
                Console.WriteLine("[2] Add Menu Item");
                Console.WriteLine("[3] Update Item Availability");
                Console.WriteLine("[4] Remove Menu Item");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        menuService.DisplayMenu(storeID);
                        break;

                    case "2":
                        menuService.AddMenuItem(storeID);
                        break;

                    case "3":
                        menuService.UpdateItemAvailability(storeID);
                        break;

                    case "4":
                        menuService.RemoveMenuItem(storeID);
                        break;

                    case "0":
                        isManaging = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                if (isManaging)
                {
                    Pause();
                }
            }
        }

        // Handle sales reports
        private void HandleSalesReports(int storeID)
        {
            bool isViewing = true;

            while (isViewing)
            {
                Console.Clear();

                Console.WriteLine("\n========== SALES REPORTS ==========");
                Console.WriteLine("[1] View Sales Report");
                Console.WriteLine("[2] View Best-Selling Items");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        reportService.DisplaySalesReport(storeID);
                        break;

                    case "2":
                        reportService.DisplayBestSellingItems(storeID);
                        break;

                    case "0":
                        isViewing = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                if (isViewing)
                {
                    Pause();
                }
            }
        }

        // Wait for the user before clearing the screen
        private void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
