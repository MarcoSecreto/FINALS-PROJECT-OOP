
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminStoreService
    {
        private FileManager fileManager;
        private StoreService storeService;

        public AdminStoreService()
        {
            fileManager = new FileManager();
            storeService = new StoreService();
        }

        // Display all registered stores.
        public void DisplayStores()
        {
            storeService.DisplayStores();
        }

        // Generate a unique Store ID.
        private int GenerateStoreID()
        {
            string[] records = fileManager.ReadFile("Stores.txt");

            int highestID = 0;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                {
                    continue;
                }

                int existingID;

                if (int.TryParse(data[0], out existingID))
                {
                    if (existingID > highestID)
                    {
                        highestID = existingID;
                    }
                }
            }

            return highestID + 1;
        }

        // Add a new food store.
        public void AddStore()
        {
            Console.WriteLine("\n========== ADD STORE ==========");

            Console.Write("Enter Store Name: ");
            string storeName = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(storeName) ||
                storeName.Contains("|"))
            {
                Console.WriteLine("Invalid store name.");
                return;
            }

            List<Store> stores = storeService.LoadStores();

            foreach (Store store in stores)
            {
                if (store.StoreName.Equals(
                    storeName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(
                        "A store with that name already exists."
                    );

                    return;
                }
            }

            int storeID = GenerateStoreID();

            string record = storeID + "|" + storeName + "|Open";

            fileManager.AppendToFile("Stores.txt", record);

            // Create an empty menu file for the new store.
            fileManager.EnsureStoreMenuExists(storeID);

            Console.WriteLine("\nStore added successfully!");
            Console.WriteLine("Store ID: " + storeID);
            Console.WriteLine("Store Name: " + storeName);
        }

        // Check whether a Concessionaire is assigned to the store.
        private bool HasAssignedConcessionaire(int storeID)
        {
            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                {
                    continue;
                }

                int assignedStoreID;

                if (int.TryParse(data[2], out assignedStoreID) &&
                    assignedStoreID == storeID)
                {
                    return true;
                }
            }

            return false;
        }

        // Delete an existing food store.
        public void DeleteStore()
        {
            DisplayStores();

            Console.Write("\nEnter Store ID to delete (0 to return): ");

            int storeID;

            if (!int.TryParse(Console.ReadLine(), out storeID) ||
                storeID < 0)
            {
                Console.WriteLine("Invalid Store ID.");
                return;
            }

            if (storeID == 0)
            {
                return;
            }

            // Prevent deletion if a Concessionaire is assigned.
            if (HasAssignedConcessionaire(storeID))
            {
                Console.WriteLine(
                    "\nThis store cannot be deleted because a " +
                    "Concessionaire is currently assigned to it."
                );

                Console.WriteLine(
                    "Please remove the store assignment first."
                );

                return;
            }

            string[] records = fileManager.ReadFile("Stores.txt");

            List<string> updatedRecords = new List<string>();

            bool found = false;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                {
                    updatedRecords.Add(record);
                    continue;
                }

                int savedStoreID;

                if (!int.TryParse(data[0], out savedStoreID))
                {
                    updatedRecords.Add(record);
                    continue;
                }

                if (savedStoreID == storeID)
                {
                    found = true;
                }
                else
                {
                    updatedRecords.Add(record);
                }
            }

            if (!found)
            {
                Console.WriteLine("Store not found.");
                return;
            }

            Console.Write(
                "Are you sure you want to delete this store? (Y/N): "
            );

            string confirmation =
                (Console.ReadLine() ?? "").Trim().ToUpper();

            if (confirmation != "Y")
            {
                Console.WriteLine("Store deletion cancelled.");
                return;
            }

            fileManager.WriteFile(
                "Stores.txt",
                updatedRecords.ToArray()
            );

            Console.WriteLine("Store deleted successfully.");

            // The menu file is intentionally preserved.
            // This protects historical menu data.
        }
    }
}
