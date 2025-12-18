using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.ReportGenerationSystem
{
    public class StockReportGenerator : ReportGenerator
    {
        private readonly DataGatewayFacade _facade;
        private List<StockDTO> _allStocks;
        private Dictionary<int, List<StockDTO>> _stocksGroupedByItem; // Key: ItemID
        private List<ItemDTO> _allItems;

        public StockReportGenerator(DataGatewayFacade facade)
        {
            _facade = facade;
            _allStocks = new List<StockDTO>();
            _stocksGroupedByItem = new Dictionary<int, List<StockDTO>>();
            _allItems = new List<ItemDTO>();
        }

        protected override void FetchData()
        {
            // Fetch all stocks and remove entries with Quantity == 0
            _allStocks = _facade.GetAllStocks().Where(stock => stock.Quantity > 0).ToList();

            // Fetch all items
            _allItems = _facade.GetAllItems();

            // Group stocks by ItemID and sort by ExpiryDate
            _stocksGroupedByItem = _allStocks
                .GroupBy(stock => stock.ItemID)
                .ToDictionary(
                    group => group.Key,
                    group => group.OrderBy(stock => stock.ExpiryDate).ToList()
                );
        }

        protected override void ProcessData()
        {
            // Processing is already done during grouping and sorting in FetchData.
        }

        protected override void DisplayReport()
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
            Console.WriteLine(new string('=', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== Stock Report (Batch-Wise) ==========");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('=', 80));
            Console.ResetColor();

            foreach (var itemGroup in _stocksGroupedByItem)
            {
                var item = _allItems.FirstOrDefault(i => i.ItemID == itemGroup.Key);
                if (item != null && itemGroup.Value.Any()) // Ensure there are valid stock entries
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Item: {item.Name} (Code: {item.Code})");
                    Console.WriteLine($"{"Batch Code",-30} {"Quantity",-10} {"Purchase Date",-20} {"Expiry Date",-20}");
                    Console.WriteLine(new string('-', 80));

                    Console.ResetColor();

                    foreach (var stock in itemGroup.Value)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{stock.BatchCode,-30} {stock.Quantity,-10} {stock.PurchaseDate.ToShortDateString(),-20} {stock.ExpiryDate.ToShortDateString(),-20}");
                    }

                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(new string('-', 80));
                    Console.ResetColor();
                }
            }
        }
    }
}
