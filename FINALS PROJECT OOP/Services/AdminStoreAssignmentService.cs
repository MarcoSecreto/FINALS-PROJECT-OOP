
using System;
using System.Collections.Generic;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminStoreAssignmentService
    {
        private FileManager fileManager;

        public AdminStoreAssignmentService()
        {
            fileManager = new FileManager();
        }

        // Display all current assignments.
        public void DisplayAssignments()
        {
            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            string[] users =
                fileManager.ReadFile("Users.txt");

            string[] stores =
                fileManager.ReadFile("Stores.txt");

            Console.WriteLine("\n========== STORE ASSIGNMENTS ==========");

            bool hasAssignments = false;

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int userID;
                int storeID;

                if (!int.TryParse(data[1], out userID) ||
                    !int.TryParse(data[2], out storeID))
                    continue;

                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Assignment ID: " + data[0]);
                Console.WriteLine(
                    "Concessionaire: " + GetUserName(users, userID));
                Console.WriteLine(
                    "Store: " + GetStoreName(stores, storeID));
                Console.WriteLine("Date Assigned: " + data[3]);

                hasAssignments = true;
            }

            if (!hasAssignments)
            {
                Console.WriteLine("No store assignments found.");
            }

            Console.WriteLine("----------------------------------------");
        }

        // Assign a Concessionaire to a store.
        public void AssignConcessionaireToStore()
        {
            string[] users =
                fileManager.ReadFile("Users.txt");

            string[] stores =
                fileManager.ReadFile("Stores.txt");

            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            Console.WriteLine("\n========== AVAILABLE CONCESSIONAIRES ==========");

            bool hasConcessionaires = false;

            foreach (string record in users)
            {
                string[] data = record.Split('|');

                if (data.Length == 8 &&
                    data[6] == "Concessionaire" &&
                    data[7] == "Active")
                {
                    Console.WriteLine(
                        "User ID: " + data[0] +
                        " | Name: " + data[3] + " " + data[4]);

                    hasConcessionaires = true;
                }
            }

            if (!hasConcessionaires)
            {
                Console.WriteLine("No active Concessionaires found.");
                return;
            }

            Console.WriteLine("\n========== AVAILABLE STORES ==========");

            bool hasStores = false;

            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length == 3)
                {
                    Console.WriteLine(
                        "Store ID: " + data[0] +
                        " | Store Name: " + data[1]);

                    hasStores = true;
                }
            }

            if (!hasStores)
            {
                Console.WriteLine("No stores found.");
                return;
            }

            Console.Write("\nEnter Concessionaire User ID: ");

            int userID;

            if (!int.TryParse(Console.ReadLine(), out userID) ||
                userID <= 0)
            {
                Console.WriteLine("Invalid User ID.");
                return;
            }

            if (!IsConcessionaire(users, userID))
            {
                Console.WriteLine(
                    "The selected user is not an active Concessionaire.");
                return;
            }

            // Check whether this Concessionaire already has an assignment.
            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int assignedUserID;

                if (int.TryParse(data[1], out assignedUserID) &&
                    assignedUserID == userID)
                {
                    Console.WriteLine(
                        "This Concessionaire is already assigned to a store.");

                    return;
                }
            }

            Console.Write("\nEnter Store ID: ");

            int storeID;

            if (!int.TryParse(Console.ReadLine(), out storeID) ||
                storeID <= 0)
            {
                Console.WriteLine("Invalid Store ID.");
                return;
            }

            if (!StoreExists(stores, storeID))
            {
                Console.WriteLine("Store not found.");
                return;
            }

            if (IsStoreAssigned(assignments, storeID))
            {
                Console.WriteLine(
                    "This store already has an assigned Concessionaire.");

                return;
            }

            int assignmentID = GenerateAssignmentID(assignments);

            string newAssignment =
                assignmentID + "|" +
                userID + "|" +
                storeID + "|" +
                DateTime.Now.ToString("O");

            fileManager.AppendToFile(
                "StoreAssignments.txt",
                newAssignment);

            Console.WriteLine(
                "\nConcessionaire successfully assigned to the store!");
        }

        // Reassign an existing Concessionaire to another store.
        public void ReassignConcessionaireToStore()
        {
            DisplayAssignments();

            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            string[] stores =
                fileManager.ReadFile("Stores.txt");

            Console.Write("\nEnter Assignment ID to reassign (0 to return): ");

            int assignmentID;

            if (!int.TryParse(Console.ReadLine(), out assignmentID) ||
                assignmentID < 0)
            {
                Console.WriteLine("Invalid Assignment ID.");
                return;
            }

            if (assignmentID == 0)
                return;

            int selectedIndex = -1;
            int currentStoreID = 0;
            int assignedUserID = 0;

            for (int i = 0; i < assignments.Length; i++)
            {
                string[] data = assignments[i].Split('|');

                if (data.Length != 4)
                    continue;

                int savedAssignmentID;

                if (int.TryParse(data[0], out savedAssignmentID) &&
                    savedAssignmentID == assignmentID)
                {
                    int.TryParse(data[1], out assignedUserID);
                    int.TryParse(data[2], out currentStoreID);
                    selectedIndex = i;
                    break;
                }
            }

            if (selectedIndex == -1)
            {
                Console.WriteLine("Assignment not found.");
                return;
            }

            string[] users = fileManager.ReadFile("Users.txt");

            if (!IsConcessionaire(users, assignedUserID))
            {
                Console.WriteLine(
                    "This assignment does not belong to an active Concessionaire.");

                return;
            }

            Console.WriteLine("\n========== AVAILABLE STORES ==========");

            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length == 3)
                {
                    Console.WriteLine(
                        "Store ID: " + data[0] +
                        " | Store Name: " + data[1]);
                }
            }

            Console.Write("\nEnter the new Store ID: ");

            int newStoreID;

            if (!int.TryParse(Console.ReadLine(), out newStoreID) ||
                newStoreID <= 0)
            {
                Console.WriteLine("Invalid Store ID.");
                return;
            }

            if (!StoreExists(stores, newStoreID))
            {
                Console.WriteLine("Store not found.");
                return;
            }

            if (newStoreID == currentStoreID)
            {
                Console.WriteLine(
                    "The Concessionaire is already assigned to this store.");

                return;
            }

            // Make sure another Concessionaire is not assigned to the store.
            for (int i = 0; i < assignments.Length; i++)
            {
                if (i == selectedIndex)
                    continue;

                string[] data = assignments[i].Split('|');

                if (data.Length != 4)
                    continue;

                int assignedStoreID;

                if (int.TryParse(data[2], out assignedStoreID) &&
                    assignedStoreID == newStoreID)
                {
                    Console.WriteLine(
                        "This store already has an assigned Concessionaire.");

                    return;
                }
            }

            string[] selectedAssignment =
                assignments[selectedIndex].Split('|');

            selectedAssignment[2] = newStoreID.ToString();
            selectedAssignment[3] = DateTime.Now.ToString("O");

            assignments[selectedIndex] =
                string.Join("|", selectedAssignment);

            fileManager.WriteFile(
                "StoreAssignments.txt",
                assignments);

            Console.WriteLine(
                "\nStore assignment successfully updated!");
        }

        // Remove an existing assignment.
        public void RemoveAssignment()
        {
            DisplayAssignments();

            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            Console.Write("\nEnter Assignment ID to remove (0 to return): ");

            int assignmentID;

            if (!int.TryParse(Console.ReadLine(), out assignmentID) ||
                assignmentID < 0)
            {
                Console.WriteLine("Invalid Assignment ID.");
                return;
            }

            if (assignmentID == 0)
                return;

            List<string> updatedAssignments =
                new List<string>();

            bool found = false;

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                {
                    updatedAssignments.Add(record);
                    continue;
                }

                int existingAssignmentID;

                if (int.TryParse(data[0], out existingAssignmentID) &&
                    existingAssignmentID == assignmentID)
                {
                    found = true;
                }
                else
                {
                    updatedAssignments.Add(record);
                }
            }

            if (!found)
            {
                Console.WriteLine("Assignment not found.");
                return;
            }

            fileManager.WriteFile(
                "StoreAssignments.txt",
                updatedAssignments.ToArray());

            Console.WriteLine(
                "Store assignment successfully removed.");
        }

        // Get a Concessionaire's assigned Store ID.
        public int GetAssignedStoreID(int userID)
        {
            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int assignedUserID;
                int assignedStoreID;

                if (int.TryParse(data[1], out assignedUserID) &&
                    int.TryParse(data[2], out assignedStoreID) &&
                    assignedUserID == userID)
                {
                    return assignedStoreID;
                }
            }

            return 0;
        }

        // Check whether a user is an active Concessionaire.
        private bool IsConcessionaire(string[] users, int userID)
        {
            foreach (string record in users)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                    continue;

                int existingUserID;

                if (int.TryParse(data[0], out existingUserID) &&
                    existingUserID == userID &&
                    data[6] == "Concessionaire" &&
                    data[7] == "Active")
                {
                    return true;
                }
            }

            return false;
        }

        // Check whether a store exists.
        private bool StoreExists(string[] stores, int storeID)
        {
            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                    continue;

                int existingStoreID;

                if (int.TryParse(data[0], out existingStoreID) &&
                    existingStoreID == storeID)
                {
                    return true;
                }
            }

            return false;
        }

        // Check whether a store already has an assignment.
        private bool IsStoreAssigned(string[] assignments, int storeID)
        {
            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int assignedStoreID;

                if (int.TryParse(data[2], out assignedStoreID) &&
                    assignedStoreID == storeID)
                {
                    return true;
                }
            }

            return false;
        }

        // Generate the next Assignment ID.
        private int GenerateAssignmentID(string[] assignments)
        {
            int highestID = 0;

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int existingID;

                if (int.TryParse(data[0], out existingID) &&
                    existingID > highestID)
                {
                    highestID = existingID;
                }
            }

            return highestID + 1;
        }

        // Find a user's full name using their User ID.
        private string GetUserName(string[] users, int userID)
        {
            foreach (string record in users)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                    continue;

                int existingUserID;

                if (int.TryParse(data[0], out existingUserID) &&
                    existingUserID == userID)
                {
                    return data[3] + " " + data[4];
                }
            }

            return "Unknown User";
        }

        // Find a store name using its Store ID.
        private string GetStoreName(string[] stores, int storeID)
        {
            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                    continue;

                int existingStoreID;

                if (int.TryParse(data[0], out existingStoreID) &&
                    existingStoreID == storeID)
                {
                    return data[1];
                }
            }

            return "Unknown Store";
        }
    }
}
