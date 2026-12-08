
using System;
using System.Globalization;

namespace FINALS_PROJECT_OOP.Services
{
    public class PickupDeadlineService
    {
        private FileManager fileManager;

        public PickupDeadlineService()
        {
            fileManager = new FileManager();
        }

        // Check whether any orders have passed their pickup deadline
        public void UpdateExpiredOrders()
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            bool hasChanges = false;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                // Only check orders ready for pickup
                if (data[5] != "ReadyForPickup")
                {
                    continue;
                }

                DateTime deadline;

                if (!DateTime.TryParse(
                    data[10],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out deadline))
                {
                    continue;
                }

                // Check whether the deadline has passed
                if (DateTime.Now > deadline)
                {
                    int index = Array.IndexOf(records, record);

                    if (index >= 0)
                    {
                        data[5] = "Unclaimed";
                        records[index] = string.Join("|", data);
                        hasChanges = true;
                    }
                }
            }

            // Save changes only if an order has expired
            if (hasChanges)
            {
                fileManager.WriteFile("Orders.txt", records);
                Console.WriteLine("Expired orders have been updated.");
            }
        }
    }
}
