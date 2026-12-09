
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminUserService
    {
        private FileManager fileManager;

        public AdminUserService()
        {
            fileManager = new FileManager();
        }

        // Check records for previously used User IDs.
        private int CheckUserIDs(
            string fileName,
            int userIDIndex,
            int expectedFields,
            int highestID)
        {
            string[] records = fileManager.ReadFile(fileName);

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != expectedFields)
                {
                    continue;
                }

                int savedID;

                if (int.TryParse(data[userIDIndex], out savedID))
                {
                    if (savedID > highestID)
                    {
                        highestID = savedID;
                    }
                }
            }

            return highestID;
        }

        // Generate a unique User ID.
        private int GenerateUserID()
        {
            int highestID = 0;

            // Check registered users.
            highestID = CheckUserIDs(
                "Users.txt", 0, 8, highestID);

            // Check historical orders.
            highestID = CheckUserIDs(
                "Orders.txt", 1, 11, highestID);

            // Check historical notifications.
            highestID = CheckUserIDs(
                "Notifications.txt", 1, 7, highestID);

            // Check store assignments.
            highestID = CheckUserIDs(
                "StoreAssignments.txt", 1, 4, highestID);

            return highestID + 1;
        }

        // Hash a password using SHA256.
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder result = new StringBuilder();

                foreach (byte b in hash)
                {
                    result.Append(b.ToString("X2"));
                }

                return result.ToString();
            }
        }

        // Display all registered users.
        public void DisplayUsers()
        {
            string[] records = fileManager.ReadFile("Users.txt");

            Console.WriteLine("\n========== REGISTERED USERS ==========");

            bool found = false;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                {
                    continue;
                }

                found = true;

                Console.WriteLine("--------------------------------");
                Console.WriteLine("User ID: " + data[0]);
                Console.WriteLine("Username: " + data[1]);
                Console.WriteLine("Name: " + data[3] + " " + data[4]);
                Console.WriteLine("Email: " + data[5]);
                Console.WriteLine("Role: " + data[6]);
                Console.WriteLine("Account Status: " + data[7]);
            }

            if (!found)
            {
                Console.WriteLine("No registered users found.");
            }

            Console.WriteLine("--------------------------------");
        }

        // Add a new user account.
        public void AddUser()
        {
            Console.WriteLine("\n========== ADD USER ==========");

            Console.Write("Username: ");
            string username = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                username.Contains("|"))
            {
                Console.WriteLine("Invalid username.");
                return;
            }

            string[] records = fileManager.ReadFile("Users.txt");

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length == 8 &&
                    data[1].Equals(
                        username,
                        StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Username already exists.");
                    return;
                }
            }

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(password) ||
                password.Contains("|"))
            {
                Console.WriteLine("Invalid password.");
                return;
            }

            Console.Write("First Name: ");
            string firstName = (Console.ReadLine() ?? "").Trim();

            Console.Write("Last Name: ");
            string lastName = (Console.ReadLine() ?? "").Trim();

            Console.Write("Email: ");
            string email = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                firstName.Contains("|") ||
                lastName.Contains("|") ||
                email.Contains("|"))
            {
                Console.WriteLine("Invalid user information.");
                return;
            }

            Console.WriteLine("\nSelect User Role:");
            Console.WriteLine("[1] Student");
            Console.WriteLine("[2] Faculty");
            Console.WriteLine("[3] Concessionaire");
            Console.WriteLine("[4] Admin");
            Console.Write("Choose a role: ");

            string roleChoice = Console.ReadLine() ?? "";

            string role;

            switch (roleChoice)
            {
                case "1":
                    role = "Student";
                    break;

                case "2":
                    role = "Faculty";
                    break;

                case "3":
                    role = "Concessionaire";
                    break;

                case "4":
                    role = "Admin";
                    break;

                default:
                    Console.WriteLine("Invalid role.");
                    return;
            }

            int userID = GenerateUserID();
            string passwordHash = HashPassword(password);

            string newRecord =
                userID + "|" +
                username + "|" +
                passwordHash + "|" +
                firstName + "|" +
                lastName + "|" +
                email + "|" +
                role + "|" +
                "Active";

            fileManager.AppendToFile("Users.txt", newRecord);

            Console.WriteLine("\nUser account created successfully!");
            Console.WriteLine("New User ID: " + userID);
            Console.WriteLine("Assigned Role: " + role);

            if (role == "Concessionaire")
            {
                Console.WriteLine(
                    "Remember to assign this Concessionaire to a store."
                );
            }
        }

        // Check whether a Concessionaire has an active store assignment.
        private bool HasStoreAssignment(int userID)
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

                int assignedUserID;

                if (int.TryParse(data[1], out assignedUserID) &&
                    assignedUserID == userID)
                {
                    return true;
                }
            }

            return false;
        }

        // Delete an existing user account.
        public void DeleteUser()
        {
            DisplayUsers();

            Console.Write("\nEnter User ID to delete (0 to return): ");

            int userID;

            if (!int.TryParse(Console.ReadLine(), out userID) ||
                userID < 0)
            {
                Console.WriteLine("Invalid User ID.");
                return;
            }

            if (userID == 0)
            {
                return;
            }

            string[] records = fileManager.ReadFile("Users.txt");

            List<string> updatedRecords = new List<string>();

            bool found = false;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                {
                    updatedRecords.Add(record);
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[0], out savedUserID))
                {
                    updatedRecords.Add(record);
                    continue;
                }

                if (savedUserID == userID)
                {
                    found = true;

                    // Protect Admin accounts.
                    if (data[6] == "Admin")
                    {
                        Console.WriteLine(
                            "Admin accounts cannot be deleted using this option."
                        );

                        return;
                    }

                    // Protect assigned Concessionaires.
                    if (data[6] == "Concessionaire" &&
                        HasStoreAssignment(userID))
                    {
                        Console.WriteLine(
                            "\nThis Concessionaire cannot be deleted " +
                            "because they are currently assigned to a store."
                        );

                        Console.WriteLine(
                            "Please remove their store assignment first."
                        );

                        return;
                    }
                }
                else
                {
                    updatedRecords.Add(record);
                }
            }

            if (!found)
            {
                Console.WriteLine("User not found.");
                return;
            }

            Console.Write("Confirm deletion? (Y/N): ");

            string confirmation =
                (Console.ReadLine() ?? "").Trim().ToUpper();

            if (confirmation != "Y")
            {
                Console.WriteLine("User deletion cancelled.");
                return;
            }

            fileManager.WriteFile(
                "Users.txt",
                updatedRecords.ToArray()
            );

            Console.WriteLine("User account deleted successfully.");
        }

        // Modify an existing user's password.
        public void ModifyUserPassword()
        {
            DisplayUsers();

            Console.Write("\nEnter User ID: ");

            int userID;

            if (!int.TryParse(Console.ReadLine(), out userID))
            {
                Console.WriteLine("Invalid User ID.");
                return;
            }

            if (userID <= 0)
            {
                return;
            }

            string[] records = fileManager.ReadFile("Users.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 8)
                {
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[0], out savedUserID))
                {
                    continue;
                }

                if (savedUserID == userID)
                {
                    Console.Write("Enter New Password: ");

                    string newPassword = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(newPassword) ||
                        newPassword.Contains("|"))
                    {
                        Console.WriteLine("Invalid password.");
                        return;
                    }

                    data[2] = HashPassword(newPassword);

                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Users.txt", records);

                    Console.WriteLine(
                        "Password updated successfully."
                    );

                    return;
                }
            }

            Console.WriteLine("User not found.");
        }
    }
}
