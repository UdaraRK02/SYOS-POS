using SYOS_POS.DataGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GetStocksByItemIDCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GetStocksByItemIDCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== All Available Items ===");
            Console.ResetColor();

            var items = _facade.GetAllItems();

            foreach (var Item in items)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Id: {Item.ItemID}, Code: {Item.Code}, Name: {Item.Name}, Price: {Item.Price}, Category: {Item.Category}");
                Console.ResetColor();
            }

            // Ask the user to select an Item ID
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nEnter the Item ID to view its stocks:");
            Console.ResetColor();

            // Get user input
            int itemId;
            while (true)
            {
                string input = Console.ReadLine();

                // Validate if the input is a valid integer
                if (int.TryParse(input, out itemId))
                {
                    // Check if the item ID exists
                    if (items.Any(item => item.ItemID == itemId))
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Invalid Item ID. Please enter a valid Item ID from the list.");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    Console.ResetColor();
                }
            }

            // Fetch and filter the stocks for the selected Item ID
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"=== Available Stocks for Item ID: {itemId} ===");
            Console.ResetColor();

            var stocks = _facade.GetStocksByItemID(itemId).Where(stock => stock.Quantity > 0).ToList();

            if (stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No available stocks found for the given Item ID.");
                Console.ResetColor();
            }
            else
            {
                // Print the table header
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{"Stock ID",-15} {"Item ID",-15} {"Batch Code",-30} {"Quantity",-10} {"Purchase Date",-15} {"Expiry Date",-15}");
                Console.WriteLine(new string('-', 85));  // Table separator

                // Print each stock item
                foreach (var stock in stocks)
                {
                    Console.WriteLine($"{stock.StockID,-15} {stock.ItemID,-15} {stock.BatchCode,-30} {stock.Quantity,-10} {stock.PurchaseDate.ToShortDateString(),-15} {stock.ExpiryDate.ToShortDateString(),-15}");
                }
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nPress any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
