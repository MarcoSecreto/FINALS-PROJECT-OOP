
using System;
using FINALS_PROJECT_OOP.Services;

namespace FINALS_PROJECT_OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            AuthenticationService authentication =
                new AuthenticationService();

            Console.WriteLine("===== FOOD MANAGER =====");
            Console.WriteLine("LOGIN");

            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            string role = authentication.Login(username, password);

            if (role != "")
            {
                Console.WriteLine("Welcome to Food Manager!");

                switch (role)
                {
                    case "Student":
                        Console.WriteLine("Opening Student Dashboard...");
                        break;

                    case "Faculty":
                        Console.WriteLine("Opening Faculty Dashboard...");
                        break;

                    case "Concessionaire":
                        Console.WriteLine("Opening Concessionaire Dashboard...");
                        break;

                    case "Admin":
                        Console.WriteLine("Opening Admin Dashboard...");
                        break;

                    default:
                        Console.WriteLine("Invalid user role.");
                        break;
                }
            }
        }
    }
}
