using SYOS_POS.Command;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.OnlineStore
{
    public class OnlineOrderManagementSystem : ISubsystem
    {
        private readonly CustomerDTO _loggedInCustomer;
        private readonly CommandFactory _commandFactory;

        public OnlineOrderManagementSystem(CustomerDTO loggedInCustomer, CommandFactory commandFactory)
        {
            _loggedInCustomer = loggedInCustomer;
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
                Console.WriteLine(new string('=', 38));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"=== Order Management for {_loggedInCustomer.Name} ===");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('=', 38));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[71] Place an Order");
                Console.WriteLine("[72] View All Orders");
                Console.WriteLine("[0] Logout");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('-', 30));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Choose an option: ");
                Console.ResetColor();

                string choice = Console.ReadLine();
                if (choice == "0")
                {
                    running = false;
                    return;
                }
                else if (choice == "71" || choice == "72")
                {
                    try
                    {
                        ICommand command = _commandFactory.CreateCommand(choice, _loggedInCustomer);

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
