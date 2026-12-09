
using System;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionairePaymentService
    {
        private FileManager fileManager;
        private NotificationService notificationService;

        public ConcessionairePaymentService()
        {
            fileManager = new FileManager();
            notificationService = new NotificationService();
        }

        // Display orders that still need payment confirmation.
        public void DisplayPendingPayments(int storeID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            bool found = false;

            Console.WriteLine("\n========== PENDING PAYMENTS ==========");

            foreach (string record in records)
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

                if (savedStoreID != storeID)
                {
                    continue;
                }

                if (data[8] != "Unpaid" &&
                    data[8] != "ForVerification")
                {
                    continue;
                }

                // Cash payment can only be confirmed after receipt.
                if (data[6] == "Cash" && data[5] != "Received")
                {
                    continue;
                }

                found = true;

                Console.WriteLine("--------------------------------");
                Console.WriteLine("Order ID: " + data[0]);
                Console.WriteLine("Payment Method: " + data[6]);
                Console.WriteLine("Payment Reference: " +
                    (string.IsNullOrWhiteSpace(data[7]) ? "None" : data[7]));
                Console.WriteLine("Amount: PHP " + data[4]);
                Console.WriteLine("Order Status: " + data[5]);
                Console.WriteLine("Payment Status: " + data[8]);
            }

            if (!found)
            {
                Console.WriteLine("There are no pending payments.");
            }

            Console.WriteLine("--------------------------------");
        }

        // Confirm a customer's cash payment.
        public bool ConfirmCashPayment(int orderID, int storeID)
        {
            return UpdatePaymentStatus(
                orderID,
                storeID,
                "Cash",
                "Unpaid",
                "Paid",
                "PaymentVerified"
            );
        }

        // Verify a customer's GCash payment.
        public bool VerifyGcashPayment(int orderID, int storeID)
        {
            return UpdatePaymentStatus(
                orderID,
                storeID,
                "GCash",
                "ForVerification",
                "Paid",
                "PaymentVerified"
            );
        }

        // Reject an invalid GCash payment.
        public bool RejectGcashPayment(int orderID, int storeID)
        {
            return UpdatePaymentStatus(
                orderID,
                storeID,
                "GCash",
                "ForVerification",
                "Rejected",
                "PaymentRejected"
            );
        }

        private bool UpdatePaymentStatus(
            int orderID,
            int storeID,
            string requiredMethod,
            string requiredStatus,
            string newStatus,
            string notificationType)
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
                int savedStoreID;

                if (!int.TryParse(data[0], out savedOrderID) ||
                    !int.TryParse(data[1], out savedUserID) ||
                    !int.TryParse(data[2], out savedStoreID))
                {
                    continue;
                }

                // Make sure the order belongs to this store.
                if (savedOrderID != orderID || savedStoreID != storeID)
                {
                    continue;
                }

                // Make sure the payment method and status are correct.
                if (data[6] != requiredMethod ||
                    data[8] != requiredStatus)
                {
                    Console.WriteLine(
                        "This order cannot be processed with this payment action."
                    );

                    return false;
                }

                // Cash payment requires the customer to have received the order.
                if (requiredMethod == "Cash" && data[5] != "Received")
                {
                    Console.WriteLine(
                        "Cash payment can only be confirmed after the customer receives the order."
                    );

                    return false;
                }

                // GCash verification requires a reference number.
                if (requiredMethod == "GCash" &&
                    string.IsNullOrWhiteSpace(data[7]))
                {
                    Console.WriteLine(
                        "This order has no GCash reference number."
                    );

                    return false;
                }

                // Update the payment status.
                data[8] = newStatus;

                records[i] = string.Join("|", data);

                fileManager.WriteFile("Orders.txt", records);

                // Notify the customer about the payment result.
                string message;

                if (newStatus == "Paid")
                {
                    message = "Payment for order #" + orderID +
                              " has been verified successfully.";
                }
                else
                {
                    message = "Payment for order #" + orderID +
                              " could not be verified. Please contact the Concessionaire.";
                }

                notificationService.SendNotification(
                    savedUserID,
                    message,
                    notificationType,
                    "Payment"
                );

                Console.WriteLine("Payment status updated to: " + newStatus);

                return true;
            }

            Console.WriteLine("Order not found for this store.");
            return false;
        }
    }
}
