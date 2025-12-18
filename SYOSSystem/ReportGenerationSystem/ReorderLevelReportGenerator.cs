using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.ReportGenerationSystem
{
    public class ReorderLevelReportGenerator : ReportGenerator
    {
        private readonly DataGatewayFacade _facade;
        private readonly int _reorderLevel;

        private List<ItemDTO> _allItems;
        private Dictionary<int, int> _stockQuantities; // Key: ItemID, Value: Total Stock Quantity
        private List<(string Code, string Name, int AvailableQuantity, int? ReorderQuantity)> _allItemsReport;

        public ReorderLevelReportGenerator(DataGatewayFacade facade, int reorderLevel = 50)
        {
            _facade = facade;
            _reorderLevel = reorderLevel;

            _allItems = new List<ItemDTO>();
            _stockQuantities = new Dictionary<int, int>();
            _allItemsReport = new List<(string Code, string Name, int AvailableQuantity, int? ReorderQuantity)>();
        }

        protected override void FetchData()
        {
            // Fetch all registered items
            _allItems = _facade.GetAllItems();

            // Fetch all stock data
            var allStocks = _facade.GetAllStocks();
            foreach (var stock in allStocks)
            {
                if (_stockQuantities.ContainsKey(stock.ItemID))
                {
                    _stockQuantities[stock.ItemID] += stock.Quantity;
                }
                else
                {
                    _stockQuantities[stock.ItemID] = stock.Quantity;
                }
            }
        }

        protected override void ProcessData()
        {
            // Process all items for the report
            foreach (var item in _allItems)
            {
                if (_stockQuantities.TryGetValue(item.ItemID, out int availableQuantity))
                {
                    if (availableQuantity < _reorderLevel)
                    {
                        int reorderQuantity = _reorderLevel - availableQuantity;
                        _allItemsReport.Add((item.Code, item.Name, availableQuantity, reorderQuantity));
                    }
                    else
                    {
                        _allItemsReport.Add((item.Code, item.Name, availableQuantity, null)); // No reorder needed
                    }
                }
                else
                {
                    // Item is not in stock, so the full reorder level is needed
                    _allItemsReport.Add((item.Code, item.Name, 0, _reorderLevel));
                }
            }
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
            Console.WriteLine(new string('=', 75));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== Reorder Level Report ==========");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('=', 75));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Reorder Level: {_reorderLevel}");
            Console.WriteLine(new string('-', 75));
            Console.WriteLine($"{"Item Code",-15} {"Item Name",-25} {"Available",-15} {"Reorder",-15}");
            Console.WriteLine(new string('-', 75));
            Console.ResetColor();

            foreach (var item in _allItemsReport)
            {
                if (item.ReorderQuantity.HasValue)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow; // Items that need reorder
                    Console.WriteLine($"{item.Code,-15} {item.Name,-25} {item.AvailableQuantity,-15} {item.ReorderQuantity.Value,-15}");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green; // Items sufficiently stocked
                    Console.WriteLine($"{item.Code,-15} {item.Name,-25} {item.AvailableQuantity,-15} {"-",-15}");
                }
            }

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 75));
            Console.ResetColor();
        }
    }
}
