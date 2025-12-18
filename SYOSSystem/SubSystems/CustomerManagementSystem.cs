using SYOS_POS.Command;
using SYOS_POS.Command.Commands;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.SubSystems
{
    public class CustomerManagementSystem : ISubsystem
    {
        private CommandFactory _commandFactory;

        public CustomerManagementSystem(CommandFactory commandFactory)
        {
            _commandFactory = commandFactory;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(@"  
╔═╗╦ ╦╔═╗╔═╗  ╔═╗╔╦╗╔═╗╦═╗╔═╗
╚═╗╚╦╝║ ║╚═╗  ╚═╗ ║ ║ ║╠╦╝║╣ 
╚═╝ ╩ ╚═╝╚═╝  ╚═╝ ╩ ╚═╝╩╚═╚═╝
");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('=', 34));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== Customer Management System ===");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('=', 34));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[41] Add Customer");
                Console.WriteLine("[42] Get Customer by Email");
                Console.WriteLine("[43] Get Customer by Phone");
                Console.WriteLine("[0] Back to Main Menu");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('-', 30));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Choose an option: ");
                Console.ResetColor();

                string choice = Console.ReadLine();
                if (choice == "0")
                {
                    Console.Write("Exiting...");
                    running = false;
                    return;
                }
                else if (choice == "41" || choice == "42" || choice == "43")
                {
                    try
                    {
                        ICommand command = _commandFactory.CreateCommand(choice);

                        if (command != null)
                        {
                            Console.WriteLine($"Executing command: {choice}");
                            command.Execute();
                        }
                        else
                        {
                            Console.WriteLine("Invalid command. Please try again.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error executing command {choice}: {ex.Message}");
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice. Please select a valid option from the list.");
                    Console.ResetColor();
                }
            }
        }
    }
}
