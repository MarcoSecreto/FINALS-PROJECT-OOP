
using System;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminDashboardService
    {
        private AdminStoreService storeService;
        private AdminUserService userService;
        private AdminStoreAssignmentService assignmentService;

        public AdminDashboardService()
        {
            storeService = new AdminStoreService();
            userService = new AdminUserService();
            assignmentService = new AdminStoreAssignmentService();
        }

        public void RunDashboard()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("\n========== ADMIN DASHBOARD ==========");
                Console.WriteLine("[1] Manage Stores");
                Console.WriteLine("[2] Manage Users");
                Console.WriteLine("[3] Manage Store Assignments");
                Console.WriteLine("[0] Logout");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        HandleStoreManagement();
                        break;

                    case "2":
                        HandleUserManagement();
                        break;

                    case "3":
                        HandleStoreAssignmentManagement();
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

        // Store Management
        private void HandleStoreManagement()
        {
            bool isManaging = true;

            while (isManaging)
            {
                Console.Clear();

                Console.WriteLine("\n========== STORE MANAGEMENT ==========");
                Console.WriteLine("[1] View Stores");
                Console.WriteLine("[2] Add Store");
                Console.WriteLine("[3] Delete Store");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        storeService.DisplayStores();
                        break;

                    case "2":
                        storeService.AddStore();
                        break;

                    case "3":
                        storeService.DeleteStore();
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

        // User Management
        private void HandleUserManagement()
        {
            bool isManaging = true;

            while (isManaging)
            {
                Console.Clear();

                Console.WriteLine("\n========== USER MANAGEMENT ==========");
                Console.WriteLine("[1] View Users");
                Console.WriteLine("[2] Add User");
                Console.WriteLine("[3] Delete User");
                Console.WriteLine("[4] Modify User Password");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        userService.DisplayUsers();
                        break;

                    case "2":
                        userService.AddUser();
                        break;

                    case "3":
                        userService.DeleteUser();
                        break;

                    case "4":
                        userService.ModifyUserPassword();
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

        // Store Assignment Management
        private void HandleStoreAssignmentManagement()
        {
            bool isManaging = true;

            while (isManaging)
            {
                Console.Clear();

                Console.WriteLine(
                    "\n========== STORE ASSIGNMENT MANAGEMENT ==========");

                Console.WriteLine("[1] View Store Assignments");
                Console.WriteLine("[2] Assign Concessionaire to Store");
                Console.WriteLine("[3] Reassign Concessionaire to Another Store");
                Console.WriteLine("[4] Remove Store Assignment");
                Console.WriteLine("[0] Return to Dashboard");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        assignmentService.DisplayAssignments();
                        break;

                    case "2":
                        assignmentService.AssignConcessionaireToStore();
                        break;

                    case "3":
                        assignmentService.ReassignConcessionaireToStore();
                        break;

                    case "4":
                        assignmentService.RemoveAssignment();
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

        // Wait for the user before clearing the screen.
        private void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
