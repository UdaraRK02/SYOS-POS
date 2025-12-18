using SYOS_POS.DataGateway;
using SYOS_POS.SYOSSystem.ReportGenerationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GenerateReshelveReportCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GenerateReshelveReportCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Generate Reshelve Report ===");
            Console.ResetColor();

            // Get inventory type input
            Console.Write("Enter inventory type (In-Store or Online): ");
            string inventoryType = Console.ReadLine();

            // Validate inventory type
            if (!inventoryType.Equals("In-Store", StringComparison.OrdinalIgnoreCase) &&
                !inventoryType.Equals("Online", StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid inventory type. Please enter either 'In-Store' or 'Online'.");
                Console.ResetColor();
                return;
            }

            // Get restock level input
            Console.Write("Enter restock level (e.g., 10): ");
            if (!int.TryParse(Console.ReadLine(), out int restockLevel) || restockLevel <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid restock level. Please enter a positive integer.");
                Console.ResetColor();
                return;
            }

            // Generate report
            try
            {
                var reportGenerator = new ReshelveReportGenerator(_facade, inventoryType, restockLevel);
                reportGenerator.GenerateReport();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An error occurred while generating the report: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }
    }
}
