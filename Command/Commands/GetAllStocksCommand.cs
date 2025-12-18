using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GetAllStocksCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GetAllStocksCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== All Stocks ===");
            Console.ResetColor();

            var stocks = _facade.GetAllStocks().Where(stock => stock.Quantity > 0).ToList();

            if (stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No available stocks found.");
                Console.ResetColor();
            }
            else
            {
                // Table Header
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{"Stock ID",-15} {"Item ID",-10} {"Batch Code",-30} {"Quantity",-10} {"Purchase Date",-20} {"Expiry Date",-20}");
                Console.WriteLine(new string('-', 80));  // A line separator
                Console.ResetColor();

                // Table Data
                foreach (var stock in stocks)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{stock.StockID,-15} {stock.ItemID,-10} {stock.BatchCode,-30} {stock.Quantity,-10} {stock.PurchaseDate.ToShortDateString(),-20} {stock.ExpiryDate.ToShortDateString(),-20}");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
