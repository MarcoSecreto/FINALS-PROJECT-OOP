
using System;
using System.Globalization;

namespace FINALS_PROJECT_OOP.Services
{
    public class CustomerOrderService
    {
        private FileManager fileManager;
        private NotificationService notificationService;

        public CustomerOrderService()
        {
            fileManager = new FileManager();
            notificationService = new NotificationService();
        }

        // Display orders that are ready for pickup
        public void DisplayReadyOrders(int userID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            Console.WriteLine("\n===== ORDERS READY FOR PICKUP =====");

            bool found = false;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[1], out savedUserID))
                {
                    continue;
                }

                if (savedUserID == userID &&
                    data[5] == "ReadyForPickup")
                {
                    found = true;

                    Console.WriteLine("--------------------------------");
                    Console.WriteLine("Order ID: " + data[0]);
                    Console.WriteLine("Store ID: " + data[2]);
                    Console.WriteLine("Total: PHP " + data[4]);
                    Console.WriteLine("Status: " + data[5]);
                    Console.WriteLine("Pickup Deadline: " + data[10]);
                }
            }

            if (!found)
            {
                Console.WriteLine("You have no orders ready for pickup.");
            }

            Console.WriteLine("--------------------------------");
        }

        // Confirm that the customer has received their order
        public bool ConfirmOrderReceived(int orderID, int userID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedOrderID;
                int savedUserID;

                if (!int.TryParse(data[0], out savedOrderID) ||
                    !int.TryParse(data[1], out savedUserID))
                {
                    continue;
                }

                // Check whether the order belongs to the customer
                if (savedOrderID == orderID && savedUserID == userID)
                {
                    // Only ready orders can be confirmed
                    if (data[5] != "ReadyForPickup")
                    {
                        Console.WriteLine(
                            "This order is not ready for pickup."
                        );

                        return false;
                    }

                    DateTime deadline;

                    // Check whether the pickup deadline is valid
                    if (!DateTime.TryParse(
                        data[10],
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out deadline))
                    {
                        Console.WriteLine(
                            "Unable to verify the pickup deadline."
                        );

                        return false;
                    }

                    // Check whether the pickup deadline has passed
                    if (DateTime.Now > deadline)
                    {
                        data[5] = "Unclaimed";
                        records[i] = string.Join("|", data);

                        fileManager.WriteFile("Orders.txt", records);

                        notificationService.SendNotification(
                            userID,
                            "Your order #" + orderID +
                            " has passed its pickup deadline and is now marked as Unclaimed.",
                            "PickupExpired",
                            "Order"
                        );

                        Console.WriteLine(
                            "The pickup deadline has passed. " +
                            "Your order is now marked as Unclaimed."
                        );

                        return false;
                    }

                    // Update the order status
                    data[5] = "Received";

                    // Save the updated order
                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Orders.txt", records);

                    Console.WriteLine(
                        "Order successfully marked as Received!"
                    );

                    // Cash payment remains Unpaid.
                    // The Concessionaire must confirm the payment.
                    if (data[6] == "Cash" && data[8] == "Unpaid")
                    {
                        Console.WriteLine(
                            "Please wait for the Concessionaire " +
                            "to confirm your cash payment."
                        );
                    }

                    return true;
                }
            }

            Console.WriteLine(
                "Order not found or does not belong to your account."
            );

            return false;
        }
    }
}
