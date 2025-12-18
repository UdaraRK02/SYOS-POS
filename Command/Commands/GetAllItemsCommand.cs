using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GetAllItemsCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GetAllItemsCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== All Items ===");
            Console.ResetColor();

            // Fetch all items
            var items = _facade.GetAllItems();

            // Print the header with columns
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{"Code",-15} {"Name",-30} {"Price",-10} {"Category",-20}");
            Console.WriteLine(new string('-', 75));
            Console.ResetColor();

            // Display each item in a table-like format
            foreach (var item in items)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{item.Code,-15} {item.Name,-30} {"Rs. " + item.Price,-10} {item.Category,-20}");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nPress any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
