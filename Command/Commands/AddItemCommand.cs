using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class AddItemCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public AddItemCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Add Item ===");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Code: ");
            Console.ResetColor();
            string code = GenerateItemCodeFromUser();
            if (string.IsNullOrEmpty(code))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failled to generate an ItemCode. Item code cannot be empty or null. Please try again.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Add Item ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Code: " + code);
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Name: ");
            Console.ResetColor();
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid input. Name cannot be empty or whitespace. Please try again.");
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Price: ");
            Console.ResetColor();
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid price. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            if (price <= 0) 
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid price. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Description: ");
            Console.ResetColor();
            string description = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Category: ");
            Console.ResetColor();
            string category = Console.ReadLine();

            var item = new ItemDTO
            {
                Code = code,
                Name = name,
                Price = price,
                Description = description,
                Category = category
            };

            _facade.AddItem(item);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }

        public static string GenerateItemCodeFromUser()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Generate Item Code ===");
            Console.ResetColor();

            // Get category input
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Item Category: ");
            Console.ResetColor();
            string category = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(category))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Category cannot be empty. Press any key to retry...");
                Console.ResetColor();
                Console.ReadKey();
                return null;
            }

            // Get item name input
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Item Name: ");
            Console.ResetColor();
            string itemName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(itemName))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Item name cannot be empty. Press any key to retry...");
                Console.ResetColor();
                Console.ReadKey();
                return null;
            }

            // Get ID input
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter Item ID (numeric): ");
            Console.ResetColor();
            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid ID. Press any key to retry...");
                Console.ResetColor();
                Console.ReadKey();
                return null;
            }

            // Generate the item code
            string categoryCode = category.Length >= 3 ? category.Substring(0, 3).ToUpper() : category.ToUpper();
            string shortName = new string(itemName.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
            shortName = shortName.Length >= 3 ? shortName.Substring(0, 3) : shortName;
            string formattedID = id.ToString("D3");

            string itemCode = $"{categoryCode}-{shortName}-{formattedID}";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Generated Item Code: {itemCode}");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();

            return itemCode;
        }
    }
}
