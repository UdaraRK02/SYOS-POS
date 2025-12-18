using SYOS_POS.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.SubSystems
{
    public class ReportGenerationSystem : ISubsystem
    {
        private CommandFactory _commandFactory;

        public ReportGenerationSystem(CommandFactory commandFactory)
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
                Console.WriteLine("====== Report Generation ======");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('=', 31));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[81] Generate Total Sales Report");
                Console.WriteLine("[82] Generate Item Reshelve Report");
                Console.WriteLine("[83] Generate Stock Reorder Level Report");
                Console.WriteLine("[84] Generate Available Stock Report");
                Console.WriteLine("[85] Generate All Bill Report");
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
                else if (choice == "81" || choice == "82" || choice == "83" || choice == "84" || choice == "85")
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
