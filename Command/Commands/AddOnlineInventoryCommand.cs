using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class AddOnlineInventoryCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public AddOnlineInventoryCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== All Items ===");
            Console.ResetColor();

            var allItems = _facade.GetAllItems();

            if (allItems.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No items found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            foreach (var item in allItems)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Item ID: {item.ItemID}, Name: {item.Name}, Code: {item.Code}, Price: {item.Price}, Category: {item.Category}");
            }
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Select Item to Add to Online Inventory ===");
            Console.ResetColor();
            Console.Write("Enter Item ID: ");
            if (!int.TryParse(Console.ReadLine(), out int itemID))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid Item ID. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var stocks = _facade.GetStocksByItemID(itemID);

            if (stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No stock found for the selected item.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Stocks Available for Selected Item ===");
            Console.ResetColor();
            stocks = stocks.OrderBy(s => s.ExpiryDate).ThenBy(s => s.PurchaseDate).ToList();

            foreach (var stock in stocks)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Stock ID: {stock.StockID}, Batch Code: {stock.BatchCode}, Quantity: {stock.Quantity}, Purchase Date: {stock.PurchaseDate.ToShortDateString()}, Expiry Date: {stock.ExpiryDate.ToShortDateString()}");
            }
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter the Quantity to add to Online Inventory: ");
            Console.ResetColor();
            if (!int.TryParse(Console.ReadLine(), out int quantityToAdd) || quantityToAdd <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid quantity. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            int remainingQuantity = quantityToAdd;
            foreach (var stock in stocks)
            {
                if (remainingQuantity <= 0)
                    break;

                if (stock.Quantity <= 0)
                    continue;

                int usedQuantity = Math.Min(stock.Quantity, remainingQuantity);

                _facade.ReduceStockQuantity(stock.StockID, stock.Quantity - usedQuantity);

                OnlineStoreInventoryDTO inventory = new OnlineStoreInventoryDTO
                {
                    ItemID = stock.ItemID,
                    StockID = stock.StockID,
                    QuantityAvailable = usedQuantity
                };

                _facade.AddOnlineStoreInventory(inventory);

                remainingQuantity -= usedQuantity;

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Added {usedQuantity} units from Stock ID {stock.StockID} to Online Inventory.");
            }
            Console.ResetColor();

            if (remainingQuantity > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Not enough stock available to add the requested quantity. {remainingQuantity} units were not added.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Online inventory addition completed successfully.");
                Console.ResetColor();
            }

            Console.ReadKey();
        }
    }
}
