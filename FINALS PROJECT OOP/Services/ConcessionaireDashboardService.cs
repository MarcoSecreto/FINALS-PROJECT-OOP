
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

        public ConcessionaireDashboardService()
        {
            orderQueue = new ConcessionaireOrderService();
            orderService = new OrderService();
            deadlineService = new PickupDeadlineService();
            paymentService = new ConcessionairePaymentService();
            menuService = new ConcessionaireMenuService();
            reportService = new ConcessionaireReportService();
        }

        public void RunDashboard(int storeID)
        {
            bool isRunning = true;

            while (isRunning)
            {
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
                        break;
                }
            }
        }

        private void HandleIncomingOrders(int storeID)
        {
            bool isViewing = true;

            while (isViewing)
            {
                orderQueue.DisplayNextIncomingOrder(storeID);

                Console.WriteLine("\n[1] Accept Order");
                Console.WriteLine("[2] Reject Order");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        var incomingOrder = orderQueue.GetNextIncomingOrder(storeID);

                        if (incomingOrder != null)
                        {
                            orderQueue.AcceptOrder(incomingOrder.OrderID, storeID);
                        }
                        else
                        {
                            Console.WriteLine("There are no incoming orders.");
                            isViewing = false;
                        }
                        break;

                    case "2":
                        var orderToReject = orderQueue.GetNextIncomingOrder(storeID);

                        if (orderToReject != null)
                        {
                            orderQueue.RejectOrder(orderToReject.OrderID, storeID);
                        }
                        else
                        {
                            Console.WriteLine("There are no incoming orders.");
                            isViewing = false;
                        }
                        break;

                    case "0":
                        isViewing = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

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

        private void HandleMarkReadyForPickup(int storeID)
        {
            DisplayPendingOrders(storeID);

            Console.Write("\nEnter Order ID to mark as ready (0 to return): ");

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

            int pickupMinutes = 10;

            orderService.MarkOrderReadyForPickup(
                orderID,
                storeID,
                pickupMinutes
            );
        }

        private void HandlePayments(int storeID)
        {
            bool isManaging = true;

            while (isManaging)
            {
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
                    continue;
                }

                Console.Write("Enter Order ID: ");

                int orderID;

                if (!int.TryParse(Console.ReadLine(), out orderID))
                {
                    Console.WriteLine("Invalid Order ID.");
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

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        private void HandleMenuManagement(int storeID)
        {
            bool isManaging = true;

            while (isManaging)
            {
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
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }
        }

        private void HandleSalesReports(int storeID)
        {
            bool isViewing = true;

            while (isViewing)
            {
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
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }
        }
    }
}
