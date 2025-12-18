using SYOS_POS.Command;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.SubSystems
{
    public class InventoryManagementSystem : ISubsystem
    {
        private CommandFactory _commandFactory;

        public InventoryManagementSystem(CommandFactory commandFactory)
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
                Console.WriteLine(new string('=', 31));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("==== Inventory Management ====");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('=', 31));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[31] Add In-Store Inventory");
                Console.WriteLine("[32] View All In-Store Inventory Levels");
                Console.WriteLine("[33] Add Online Store Inventory");
                Console.WriteLine("[34] View All Online Store Inventory Levels");
                Console.WriteLine("[0] Back to Main Menu");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('-', 30));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Select an option: ");
                Console.ResetColor();

                string choice = Console.ReadLine();
                if (choice == "0")
                {
                    Console.Write("Exiting...");
                    running = false;
                    return;
                }
                else if (choice == "31" || choice == "32" || choice == "33" || choice == "34")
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
