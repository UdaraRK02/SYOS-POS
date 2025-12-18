using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.ReportGenerationSystem
{
    public class ReshelveReportGenerator : ReportGenerator
    {
        private readonly DataGatewayFacade _facade;
        private readonly string _inventoryType; // "In-Store" or "Online"
        private readonly int _restockLevel;

        private List<ItemDTO> _allItems;
        private Dictionary<int, int> _inventoryQuantities; // Key: ItemID, Value: Quantity
        private Dictionary<int, (string Code, string Name, int QuantityToReshelve, int AvailableQuantity)> _itemsReport;

        public ReshelveReportGenerator(DataGatewayFacade facade, string inventoryType, int restockLevel)
        {
            _facade = facade;
            _inventoryType = inventoryType;
            _restockLevel = restockLevel;

            _allItems = new List<ItemDTO>();
            _inventoryQuantities = new Dictionary<int, int>();
            _itemsReport = new Dictionary<int, (string Code, string Name, int QuantityToReshelve, int AvailableQuantity)>();
        }

        protected override void FetchData()
        {
            _allItems = _facade.GetAllItems();

            if (_inventoryType.Equals("In-Store", StringComparison.OrdinalIgnoreCase))
            {
                var inStoreInventories = _facade.GetAllInStoreInventories();
                foreach (var inventory in inStoreInventories)
                {
                    if (_inventoryQuantities.ContainsKey(inventory.ItemID))
                    {
                        _inventoryQuantities[inventory.ItemID] += inventory.QuantityOnShelf;
                    }
                    else
                    {
                        _inventoryQuantities[inventory.ItemID] = inventory.QuantityOnShelf;
                    }
                }
            }
            else if (_inventoryType.Equals("Online", StringComparison.OrdinalIgnoreCase))
            {
                var onlineInventories = _facade.GetAllOnlineStoreInventories();
                foreach (var inventory in onlineInventories)
                {
                    if (_inventoryQuantities.ContainsKey(inventory.ItemID))
                    {
                        _inventoryQuantities[inventory.ItemID] += inventory.QuantityAvailable;
                    }
                    else
                    {
                        _inventoryQuantities[inventory.ItemID] = inventory.QuantityAvailable;
                    }
                }
            }
        }

        protected override void ProcessData()
        {
            foreach (var item in _allItems)
            {
                int availableQuantity = _inventoryQuantities.TryGetValue(item.ItemID, out int quantity) ? quantity : 0;
                int quantityToReshelve = availableQuantity < _restockLevel ? _restockLevel - availableQuantity : 0;
                _itemsReport[item.ItemID] = (item.Code, item.Name, quantityToReshelve, availableQuantity);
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
            Console.WriteLine(new string('=', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"========== Reshelve Report for {_inventoryType} Inventory ==========");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('=', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Restock Level: {_restockLevel}");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"{"Item Code",-15} {"Item Name",-25} {"Quantity to Reshelve",-25} {"Available Quantity",-20}");
            Console.WriteLine(new string('-', 80));
            Console.ResetColor();

            foreach (var item in _itemsReport.Values)
            {
                Console.ForegroundColor = item.QuantityToReshelve > 0 ? ConsoleColor.Yellow : ConsoleColor.Green;
                Console.WriteLine($"{item.Code,-15} {item.Name,-25} {item.QuantityToReshelve,-25} {item.AvailableQuantity,-20}");
            }

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 80));
            Console.ResetColor();
        }
    }
}
