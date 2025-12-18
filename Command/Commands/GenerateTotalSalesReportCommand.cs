using SYOS_POS.DataGateway;
using SYOS_POS.SYOSSystem.ReportGenerationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GenerateTotalSalesReportCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GenerateTotalSalesReportCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Generate Total Sales Report ===");
            Console.ResetColor();

            // Get report date input
            Console.Write("Enter report date (YYYY-MM-DD): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime reportDate))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid date format. Please try again.");
                Console.ResetColor();
                return;
            }

            // Get transaction type input
            Console.Write("Enter transaction type (e.g., In-Store, Online): ");
            string transactionType = Console.ReadLine();

            // Validate transaction type
            if (!transactionType.Equals("In-Store", StringComparison.OrdinalIgnoreCase) &&
                !transactionType.Equals("Online", StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid transaction type. Please enter either 'In-Store' or 'Online'.");
                Console.ResetColor();
                return;
            }

            // Generate report
            try
            {
                var reportGenerator = new TotalSalesReportGenerator(_facade, reportDate, transactionType);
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
