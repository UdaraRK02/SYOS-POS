using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class UpdateItemCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public UpdateItemCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Update Item ===");
            Console.ResetColor();

            var items = _facade.GetAllItems();
            foreach (var item in items)
            {
                Console.WriteLine($"Code: {item.Code}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter the Code of the item to update: ");
            Console.ResetColor();
            string code = Console.ReadLine();

            // Fetch the existing item to update
            var existingItem = _facade.GetItemByCode(code);
            if (existingItem == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Item with the specified code not found.");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            // Prompt the user for new details
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Current Name: {existingItem.Name}");
            Console.ResetColor();
            Console.Write("New Name (Leave blank to keep current): ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                name = existingItem.Name;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Current Price: {existingItem.Price}");
            Console.ResetColor();
            Console.Write("New Price (Leave blank to keep current): ");
            string priceInput = Console.ReadLine();
            decimal price = existingItem.Price; // Default to the current price
            if (!string.IsNullOrWhiteSpace(priceInput) && !decimal.TryParse(priceInput, out price))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid price input.");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            if (price <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid price input.");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Current Description: {existingItem.Description}");
            Console.ResetColor();
            Console.Write("New Description (Leave blank to keep current): ");
            string description = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(description))
            {
                description = existingItem.Description;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Current Category: {existingItem.Category}");
            Console.ResetColor();
            Console.Write("New Category (Leave blank to keep current): ");
            string category = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(category))
            {
                category = existingItem.Category;
            }

            // Create the updated item DTO
            var updatedItem = new ItemDTO
            {
                Code = code,
                Name = name,
                Price = price,
                Description = description,
                Category = category
            };

            // Update the item in the database via the facade
            _facade.UpdateItem(updatedItem);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
