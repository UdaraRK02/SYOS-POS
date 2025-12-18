using SYOS_POS.DataGateway;
using SYOS_POS.SYOSSystem.ReportGenerationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GenerateReorderLevelReportCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GenerateReorderLevelReportCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Generate Reorder Level Report ===");
            Console.ResetColor();

            // Get reorder level input
            Console.Write("Enter reorder level (Def., 50): ");
            if (!int.TryParse(Console.ReadLine(), out int reorderLevel) || reorderLevel <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid reorder level. Please enter a positive integer.");
                Console.ResetColor();
                return;
            }

            // Generate report
            try
            {
                var reportGenerator = new ReorderLevelReportGenerator(_facade, reorderLevel);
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
