/* Jeff O'Hara
 * 5-27-26
 * 
 * File Organizer simulator where a C# console app manages files entered by the user and sorts them accordingly.
 * The user will be given the choice to add, view, search all and view an organization summary of all files.
 */

using System;

namespace FileOrganizerSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            FileOrganizer organizer = new FileOrganizer();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("     FILE ORGANIZER SIMULATOR");
                Console.WriteLine("================================");
                Console.WriteLine("This app simulates organizing files by extension.");
                Console.WriteLine();
                Console.WriteLine("1. Add simulated file");
                Console.WriteLine("2. View all files");
                Console.WriteLine("3. Search files");
                Console.WriteLine("4. View organization summary");
                Console.WriteLine("5. Exit");
                Console.Write("\nEnter your choice, such as 1 or 2: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    organizer.AddFile();
                }
                else if (choice == "2")
                {
                    organizer.ViewAllFiles();
                }
                else if (choice == "3")
                {
                    organizer.SearchFiles();
                }
                else if (choice == "4")
                {
                    organizer.OrganizeFiles();
                }
                else if (choice == "5")
                {
                    running = false;
                    Console.WriteLine("Exiting File Organizer Simulator.");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please choose 1 through 5.");
                }
            }
        }
    }
}