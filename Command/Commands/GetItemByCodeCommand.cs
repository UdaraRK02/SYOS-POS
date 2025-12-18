using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GetItemByCodeCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GetItemByCodeCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Get Item Info ===");
            Console.ResetColor();

            Console.Write("Code of the item: ");
            string code = Console.ReadLine();

            var item = _facade.GetItemByCode(code);

            if (item != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Item Code: {item.Code} | Name: {item.Name} | Price: {item.Price} | Category: {item.Category}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Item with Code {code} not found.");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
