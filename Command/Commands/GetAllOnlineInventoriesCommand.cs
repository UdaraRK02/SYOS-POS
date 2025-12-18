using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GetAllOnlineInventoriesCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GetAllOnlineInventoriesCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Total Online Store Inventory by Item ===");
            Console.ResetColor();

            // Fetch all online store inventories
            var inventories = _facade.GetAllOnlineStoreInventories();

            // Check if inventories are empty
            if (inventories.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No online store inventories found.");
                Console.ResetColor();
            }
            else
            {
                // Dictionary to store total quantity by ItemID
                var itemTotals = new Dictionary<int, int>();

                // Sum quantities for each ItemID
                foreach (var inventory in inventories)
                {
                    if (itemTotals.ContainsKey(inventory.ItemID))
                    {
                        itemTotals[inventory.ItemID] += inventory.QuantityAvailable;
                    }
                    else
                    {
                        itemTotals[inventory.ItemID] = inventory.QuantityAvailable;
                    }
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{"Item Code",-15} {"Item Name",-20} {"Total Quantity",-15}");
                Console.ResetColor();
                Console.WriteLine(new string('-', 50));

                // Display total quantity for each item
                foreach (var itemID in itemTotals.Keys)
                {
                    var item = _facade.GetItemByID(itemID); // Fetch item details

                    if (item != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"{item.Code,-15} {item.Name,-20} {itemTotals[itemID],-15}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"Unknown Item ID: {itemID}, Total Quantity: {itemTotals[itemID]}");
                        Console.ResetColor();
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
