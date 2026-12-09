
using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class OrderService
    {
        private FileManager fileManager;
        private NotificationService notificationService;

        public OrderService()
        {
            fileManager = new FileManager();
            notificationService = new NotificationService();
        }

        // Generate the next available Order ID
        private int GenerateOrderID()
        {
            string[] orders = fileManager.ReadFile("Orders.txt");
            int highestID = 1000;

            foreach (string record in orders)
            {
                string[] data = record.Split('|');
                int savedID;

                if (data.Length > 0 &&
                    int.TryParse(data[0], out savedID))
                {
                    if (savedID > highestID)
                    {
                        highestID = savedID;
                    }
                }
            }

            return highestID + 1;
        }

        // Generate the next available Order Item ID
        private int GenerateOrderItemID()
        {
            string[] items = fileManager.ReadFile("OrderItems.txt");
            int highestID = 0;

            foreach (string record in items)
            {
                string[] data = record.Split('|');
                int savedID;

                if (data.Length > 0 &&
                    int.TryParse(data[0], out savedID))
                {
                    if (savedID > highestID)
                    {
                        highestID = savedID;
                    }
                }
            }

            return highestID + 1;
        }

        // Create and save a new order
        public Order CreateOrder(int userID, int storeID,
                                 double totalAmount,
                                 string paymentMethod,
                                 string paymentReferenceNumber)
        {
            int orderID = GenerateOrderID();
            DateTime orderDate = DateTime.Now;

            string orderStatus = "Pending";
            string paymentStatus;

            if (paymentMethod == "Cash")
            {
                paymentStatus = "Unpaid";
            }
            else
            {
                paymentStatus = "ForVerification";
            }

            Order newOrder = new Order(
                orderID, userID, storeID, orderDate,
                totalAmount, orderStatus, paymentMethod,
                paymentReferenceNumber, paymentStatus,
                null, null
            );

            string record =
                orderID + "|" +
                userID + "|" +
                storeID + "|" +
                orderDate.ToString("O") + "|" +
                totalAmount.ToString(CultureInfo.InvariantCulture) + "|" +
                orderStatus + "|" +
                paymentMethod + "|" +
                paymentReferenceNumber + "|" +
                paymentStatus + "||";

            fileManager.AppendToFile("Orders.txt", record);

            Console.WriteLine("Order successfully created!");
            Console.WriteLine("Order ID: " + orderID);

            return newOrder;
        }

        // Add a food item to an existing order
        public OrderItem AddOrderItem(int orderID, int itemID,
                                      int quantity, double unitPrice)
        {
            if (quantity <= 0 || unitPrice < 0)
            {
                Console.WriteLine("Invalid quantity or price.");
                return null;
            }

            int orderItemID = GenerateOrderItemID();

            OrderItem newItem = new OrderItem(
                orderItemID, orderID, itemID, quantity, unitPrice
            );

            string record =
                orderItemID + "|" +
                orderID + "|" +
                itemID + "|" +
                quantity + "|" +
                unitPrice.ToString(CultureInfo.InvariantCulture) + "|" +
                newItem.Subtotal.ToString(CultureInfo.InvariantCulture);

            fileManager.AppendToFile("OrderItems.txt", record);

            return newItem;
        }

        // Retrieve all food items belonging to an order
        public List<OrderItem> GetOrderItems(int orderID)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            string[] records = fileManager.ReadFile("OrderItems.txt");

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int orderItemID;
                int savedOrderID;
                int itemID;
                int quantity;
                double unitPrice;

                if (!int.TryParse(data[0], out orderItemID) ||
                    !int.TryParse(data[1], out savedOrderID) ||
                    !int.TryParse(data[2], out itemID) ||
                    !int.TryParse(data[3], out quantity) ||
                    !double.TryParse(data[4], NumberStyles.Float,
                        CultureInfo.InvariantCulture, out unitPrice))
                {
                    continue;
                }

                if (savedOrderID == orderID)
                {
                    OrderItem item = new OrderItem(
                        orderItemID, savedOrderID, itemID,
                        quantity, unitPrice
                    );

                    orderItems.Add(item);
                }
            }

            return orderItems;
        }

        // Convert a TXT record into an Order object
        private Order ConvertRecordToOrder(string record)
        {
            string[] data = record.Split('|');

            if (data.Length != 11)
            {
                return null;
            }

            int orderID;
            int userID;
            int storeID;
            double totalAmount;
            DateTime orderDate;

            if (!int.TryParse(data[0], out orderID) ||
                !int.TryParse(data[1], out userID) ||
                !int.TryParse(data[2], out storeID) ||
                !DateTime.TryParse(data[3], out orderDate) ||
                !double.TryParse(data[4], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out totalAmount))
            {
                return null;
            }

            DateTime? readyForPickupAt = null;
            DateTime? pickupDeadline = null;
            DateTime parsedDate;

            if (DateTime.TryParse(data[9], out parsedDate))
            {
                readyForPickupAt = parsedDate;
            }

            if (DateTime.TryParse(data[10], out parsedDate))
            {
                pickupDeadline = parsedDate;
            }

            return new Order(
                orderID, userID, storeID, orderDate,
                totalAmount, data[5], data[6], data[7],
                data[8], readyForPickupAt, pickupDeadline
            );
        }

        // Retrieve an order using its Order ID
        public Order GetOrderByID(int orderID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            foreach (string record in records)
            {
                Order order = ConvertRecordToOrder(record);

                if (order != null && order.OrderID == orderID)
                {
                    return order;
                }
            }

            return null;
        }

        // Retrieve all orders belonging to a specific user
        public List<Order> GetOrdersByUserID(int userID)
        {
            List<Order> userOrders = new List<Order>();
            string[] records = fileManager.ReadFile("Orders.txt");

            foreach (string record in records)
            {
                Order order = ConvertRecordToOrder(record);

                if (order != null && order.UserID == userID)
                {
                    userOrders.Add(order);
                }
            }

            return userOrders;
        }

        // Retrieve all orders belonging to a specific store
        public List<Order> GetOrdersByStoreID(int storeID)
        {
            List<Order> storeOrders = new List<Order>();
            string[] records = fileManager.ReadFile("Orders.txt");

            foreach (string record in records)
            {
                Order order = ConvertRecordToOrder(record);

                if (order != null && order.StoreID == storeID)
                {
                    storeOrders.Add(order);
                }
            }

            return storeOrders;
        }

        // Retrieve current orders belonging to a user
        public List<Order> GetCurrentOrders(int userID)
        {
            List<Order> currentOrders = new List<Order>();
            List<Order> userOrders = GetOrdersByUserID(userID);

            foreach (Order order in userOrders)
            {
                if (order.OrderStatus == "Pending" ||
                    order.OrderStatus == "Accepted" ||
                    order.OrderStatus == "ReadyForPickup")
                {
                    currentOrders.Add(order);
                }
            }

            return currentOrders;
        }

        // Retrieve past orders belonging to a user
        public List<Order> GetPastOrders(int userID)
        {
            List<Order> pastOrders = new List<Order>();
            List<Order> userOrders = GetOrdersByUserID(userID);

            foreach (Order order in userOrders)
            {
                if (order.OrderStatus == "Received" ||
                    order.OrderStatus == "Unclaimed" ||
                    order.OrderStatus == "Rejected")
                {
                    pastOrders.Add(order);
                }
            }

            return pastOrders;
        }

        // Display current orders
        public void DisplayCurrentOrders(int userID)
        {
            List<Order> orders = GetCurrentOrders(userID);

            Console.WriteLine("\n========== CURRENT ORDERS ==========");

            if (orders.Count == 0)
            {
                Console.WriteLine("You have no current orders.");
                return;
            }

            foreach (Order order in orders)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Order ID: " + order.OrderID);
                Console.WriteLine("Store ID: " + order.StoreID);
                Console.WriteLine("Date: " + order.OrderDate);
                Console.WriteLine("Total: PHP " +
                    order.TotalAmount.ToString("F2"));
                Console.WriteLine("Status: " + order.OrderStatus);
            }

            Console.WriteLine("--------------------------------");
        }

        // Display past orders
        public void DisplayPastOrders(int userID)
        {
            List<Order> orders = GetPastOrders(userID);

            Console.WriteLine("\n========== PAST ORDERS ==========");

            if (orders.Count == 0)
            {
                Console.WriteLine("You have no past orders.");
                return;
            }

            foreach (Order order in orders)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Order ID: " + order.OrderID);
                Console.WriteLine("Store ID: " + order.StoreID);
                Console.WriteLine("Date: " + order.OrderDate);
                Console.WriteLine("Total: PHP " +
                    order.TotalAmount.ToString("F2"));
                Console.WriteLine("Status: " + order.OrderStatus);
            }

            Console.WriteLine("--------------------------------");
        }

        // Display a complete order
        public void DisplayOrder(int orderID)
        {
            Order order = GetOrderByID(orderID);

            if (order == null)
            {
                Console.WriteLine("Order not found.");
                return;
            }

            Console.WriteLine("\n========== ORDER DETAILS ==========");
            Console.WriteLine("Order ID: " + order.OrderID);
            Console.WriteLine("Customer ID: " + order.UserID);
            Console.WriteLine("Store ID: " + order.StoreID);
            Console.WriteLine("Order Date: " + order.OrderDate);
            Console.WriteLine("Order Status: " + order.OrderStatus);

            Console.WriteLine("\n---------- FOOD ITEMS ----------");

            List<OrderItem> items = GetOrderItems(orderID);

            if (items.Count == 0)
            {
                Console.WriteLine("No food items found.");
            }
            else
            {
                foreach (OrderItem item in items)
                {
                    Console.WriteLine("Item ID: " + item.ItemID);
                    Console.WriteLine("Quantity: " + item.Quantity);
                    Console.WriteLine("Unit Price: PHP " +
                        item.UnitPrice.ToString("F2"));
                    Console.WriteLine("Subtotal: PHP " +
                        item.Subtotal.ToString("F2"));
                    Console.WriteLine("--------------------------------");
                }
            }

            Console.WriteLine("Total Amount: PHP " +
                order.TotalAmount.ToString("F2"));

            Console.WriteLine("\n---------- PAYMENT ----------");
            Console.WriteLine("Payment Method: " + order.PaymentMethod);
            Console.WriteLine("Payment Status: " + order.PaymentStatus);

            if (!string.IsNullOrEmpty(order.PaymentReferenceNumber))
            {
                Console.WriteLine("Reference Number: " +
                    order.PaymentReferenceNumber);
            }

            Console.WriteLine("===================================");
        }

        // Display all orders belonging to a specific user
        public void DisplayUserOrders(int userID)
        {
            List<Order> userOrders = GetOrdersByUserID(userID);

            Console.WriteLine("\n========== MY ORDERS ==========");

            if (userOrders.Count == 0)
            {
                Console.WriteLine("You have no orders yet.");
                return;
            }

            foreach (Order order in userOrders)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Order ID: " + order.OrderID);
                Console.WriteLine("Store ID: " + order.StoreID);
                Console.WriteLine("Order Date: " + order.OrderDate);
                Console.WriteLine("Total: PHP " +
                    order.TotalAmount.ToString("F2"));
                Console.WriteLine("Status: " + order.OrderStatus);
                Console.WriteLine("Payment: " + order.PaymentMethod);
                Console.WriteLine("Payment Status: " + order.PaymentStatus);
            }

            Console.WriteLine("--------------------------------");
        }

        // Mark an accepted order as ready for pickup
        // Only the order's assigned store can perform this action
        public bool MarkOrderReadyForPickup(
            int orderID, int storeID, int pickupMinutes)
        {
            if (pickupMinutes <= 0)
            {
                Console.WriteLine("Invalid pickup time limit.");
                return false;
            }

            string[] records = fileManager.ReadFile("Orders.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedOrderID;
                int savedStoreID;
                int customerID;

                if (!int.TryParse(data[0], out savedOrderID) ||
                    !int.TryParse(data[1], out customerID) ||
                    !int.TryParse(data[2], out savedStoreID))
                {
                    continue;
                }

                if (savedOrderID == orderID &&
                    savedStoreID == storeID &&
                    data[5] == "Accepted")
                {
                    DateTime readyTime = DateTime.Now;
                    DateTime deadline = readyTime.AddMinutes(pickupMinutes);

                    data[5] = "ReadyForPickup";
                    data[9] = readyTime.ToString("O");
                    data[10] = deadline.ToString("O");

                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Orders.txt", records);

                    // Notify the customer that the order is ready
                    notificationService.SendNotification(
                        customerID,
                        "Your order #" + orderID +
                        " is ready for pickup. Please collect it before " +
                        deadline.ToString("hh:mm tt") + ".",
                        "OrderReady",
                        "Order"
                    );

                    Console.WriteLine("Order is ready for pickup!");
                    Console.WriteLine("Pickup deadline: " + deadline);
                    Console.WriteLine("Customer has been notified.");

                    return true;
                }
            }

            Console.WriteLine(
                "Order not found, does not belong to this store, or is not accepted."
            );

            return false;
        }
    }
}
