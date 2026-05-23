using System;
using FlaUI.UIA3;

namespace Sage50Automation
{
    internal static class Program
    {
        public static void Main()
        {
            Console.WriteLine("=== Sage 50 Automation ===\n");
            Console.WriteLine("Select an operation:");
            Console.WriteLine("1. Create New Company");
            Console.WriteLine("2. Open Existing Company");
            Console.WriteLine("3. Open Existing Company + Job Estimates Report");
            Console.WriteLine("4. Exit");
            Console.Write("\nEnter your choice (1-4): ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n--- Creating New Company ---\n");
                        CreateNewCompany.Run();
                        break;

                    case "2":
                        Console.WriteLine("\n--- Opening Existing Company ---\n");
                        using (var automation = new UIA3Automation())
                        {
                            var companyWindow = OpenExistingCompany.Run(automation);
                            Console.WriteLine("\nPress any key to exit...");
                            Console.ReadKey();
                        }
                        break;

                    case "3":
                        Console.WriteLine("\n--- Opening Company and Job Estimates Report ---\n");
                        using (var automation = new UIA3Automation())
                        {
                            var companyWindow = OpenExistingCompany.Run(automation);
                            OpenJobEstimatesReport.Run(companyWindow, automation);
                            Console.WriteLine("\nPress any key to exit...");
                            Console.ReadKey();
                        }
                        break;

                    case "4":
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Exiting...");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ FATAL ERROR: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}



