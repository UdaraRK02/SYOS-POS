using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.ReportGenerationSystem
{
    public class BillReportGenerator : ReportGenerator
    {
        private readonly DataGatewayFacade _facade;
        private List<BillDTO> _allBills;
        private decimal _totalRevenue;
        private int _totalTransactions;
        private decimal _averageTransactionValue;

        public BillReportGenerator(DataGatewayFacade facade)
        {
            _facade = facade;
            _allBills = new List<BillDTO>();
            _totalRevenue = 0;
            _totalTransactions = 0;
            _averageTransactionValue = 0;
        }

        protected override void FetchData()
        {
            // Fetch all bills
            _allBills = _facade.GetAllBills();
        }

        protected override void ProcessData()
        {
            // Calculate stats
            _totalTransactions = _allBills.Count;
            _totalRevenue = _allBills.Sum(bill => bill.TotalAmount);
            _averageTransactionValue = _totalTransactions > 0 ? _totalRevenue / _totalTransactions : 0;
        }

        protected override void DisplayReport()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"  
╔═╗╦ ╦╔═╗╔═╗  ╔═╗╔╦╗╔═╗╦═╗╔═╗
╚═╗╚╦╝║ ║╚═╗  ╚═╗ ║ ║ ║╠╦╝║╣ 
╚═╝ ╩ ╚═╝╚═╝  ╚═╝ ╩ ╚═╝╩╚═╚═╝
");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('=', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== Bill Report ==========");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('=', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{"Bill ID",-10} {"Customer ID",-15} {"Bill Date",-12} {"Transaction Type",-20} {"Total Amount",-15} {"Cash Tendered",-15} {"Change Returned",-15} {"Discount Applied",-15}");
            Console.WriteLine(new string('-', 80));

            Console.ResetColor();

            foreach (var bill in _allBills)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{bill.BillID,-10} {bill.CustomerID,-15} {bill.BillDate.ToShortDateString(),-12} {bill.TransactionType,-20} {"Rs. " + bill.TotalAmount,-15} {"Rs. " + (bill.CashTendered?.ToString("N2") ?? "N/A"),-15} {"Rs. " + (bill.ChangeReturned?.ToString("N2") ?? "N/A"),-15} {"Rs. " + (bill.DiscountApplied?.ToString("N2") ?? "N/A"),-15}");
            }

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{"Summary",-10}");
            Console.WriteLine(new string('-', 80));

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{"Total Transactions:",-20} {_totalTransactions,10}");
            Console.WriteLine($"{"Total Revenue:",-20} {"Rs. " + _totalRevenue,10}");
            Console.WriteLine($"{"Average Transaction Value:",-20} {"Rs. " + _averageTransactionValue.ToString("N2"),10}");
            Console.WriteLine(new string('-', 80));

            Console.ResetColor();
        }
    }
}
