
using System;
using FINALS_PROJECT_OOP.Services;

namespace FINALS_PROJECT_OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            AuthenticationService authentication =
                new AuthenticationService();

            Console.WriteLine("===== FOOD MANAGER =====");
            Console.WriteLine("LOGIN");

            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            int userID;
            string role;

            bool isLoggedIn = authentication.Login(
                username, password, out userID, out role);

            if (!isLoggedIn)
            {
                Console.WriteLine("\nLogin failed. Exiting program...");
                Pause();
                return;
            }

            Console.WriteLine("\nWelcome to Food Manager!");
            Pause();

            // Open the dashboard based on the user's role.
            switch (role)
            {
                case "Student":
                case "Faculty":
                    CustomerDashboardService customerDashboard =
                        new CustomerDashboardService();

                    customerDashboard.RunDashboard(userID);
                    break;

                case "Concessionaire":
                    AdminStoreAssignmentService assignmentService =
                        new AdminStoreAssignmentService();

                    int storeID =
                        assignmentService.GetAssignedStoreID(userID);

                    if (storeID <= 0)
                    {
                        Console.WriteLine(
                            "You are not currently assigned to a store.");

                        Pause();
                        return;
                    }

                    ConcessionaireDashboardService concessionaireDashboard =
                        new ConcessionaireDashboardService();

                    concessionaireDashboard.RunDashboard(storeID);
                    break;

                case "Admin":
                    AdminDashboardService adminDashboard =
                        new AdminDashboardService();

                    adminDashboard.RunDashboard();
                    break;

                default:
                    Console.WriteLine("Invalid user role.");
                    Pause();
                    break;
            }

            Console.Clear();

            Console.WriteLine("===== FOOD MANAGER =====");
            Console.WriteLine("\nThank you for using Food Manager!");

            Pause();
        }

        // Wait for the user before closing the program.
        static void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
