using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class AddStockCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public AddStockCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== All Items ===");
            Console.ResetColor();

            var items = _facade.GetAllItems();

            foreach (var Item in items)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Id: {Item.ItemID}, Code: {Item.Code}, Name: {Item.Name}, Price: {Item.Price}, Category: {Item.Category}");
            }
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Add Stock ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter the Item Code: ");
            Console.ResetColor();
            string code = Console.ReadLine();
            var item = _facade.GetItemByCode(code);

            if (item == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid Item ID. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Batch Code: ");
            Console.ResetColor();
            string batchCode = GenerateStockBatchCode(item.Code);
            if (string.IsNullOrEmpty(batchCode))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failled to generate an BatchCode. Please try again.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Quantity: ");
            Console.ResetColor();
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid quantity. Please enter a positive integer. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Purchase Date (yyyy-mm-dd): ");
            Console.ResetColor();
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime purchaseDate))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid purchase date. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Expiry Date (yyyy-mm-dd): ");
            Console.ResetColor();
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime expiryDate))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid expiry date. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            StockDTO stock = new StockDTO
            {
                ItemID = item.ItemID,
                BatchCode = batchCode,
                Quantity = quantity,
                PurchaseDate = purchaseDate,
                ExpiryDate = expiryDate
            };

            _facade.AddStock(stock);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Stock added successfully.");
            Console.ResetColor();
            Console.ReadKey();
        }

        public static string GenerateStockBatchCode(string itemCode)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Generate Stock Batch Code ===");
            Console.ResetColor();

            // Get Date
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Stock Date (YYYY-MM-DD): ");
            Console.ResetColor();
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime stockDate))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid Date Format. Press any key to retry...");
                Console.ResetColor();
                Console.ReadKey();
                return null;
            }

            // Get Sequence Number
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Sequence Number (numeric): ");
            Console.ResetColor();
            if (!int.TryParse(Console.ReadLine(), out int sequenceNumber) || sequenceNumber <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid Sequence Number. Press any key to retry...");
                Console.ResetColor();
                Console.ReadKey();
                return null;
            }

            // Format the components
            string formattedDate = stockDate.ToString("yyyyMMdd");
            string formattedSequence = sequenceNumber.ToString("D3"); // Ensures 3-digit format

            // Combine all parts to generate the batch code
            string batchCode = $"{itemCode}-{formattedDate}-{formattedSequence}";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Generated Stock Batch Code: {batchCode}");
            Console.ResetColor();

            return batchCode;
        }
    }
}
