using SYOS_POS.DataGateway;
using SYOS_POS.SYOSSystem.ReportGenerationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GenerateStockReportCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GenerateStockReportCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Generate Stock Report ===");
            Console.ResetColor();

            try
            {
                // Create and generate the stock report
                var reportGenerator = new StockReportGenerator(_facade);
                reportGenerator.GenerateReport();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An error occurred while generating the stock report: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();

        }
    }
}
