using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.ReportGenerationSystem
{
    public class TotalSalesReportGenerator : ReportGenerator
    {
        private readonly DataGatewayFacade _facade;
        private readonly DateTime _reportDate;
        private readonly string _transactionType;

        private List<BillDTO> _bills;
        private List<BillItemDTO> _billItems;
        private Dictionary<int, (string Name, string Code, int TotalQuantity, decimal Revenue)> _itemSummary;
        private decimal _totalRevenue;

        public TotalSalesReportGenerator(DataGatewayFacade facade, DateTime reportDate, string transactionType)
        {
            _facade = facade;
            _reportDate = reportDate;
            _transactionType = transactionType;

            _bills = new List<BillDTO>();
            _billItems = new List<BillItemDTO>();
            _itemSummary = new Dictionary<int, (string Name, string Code, int TotalQuantity, decimal Revenue)>();
            _totalRevenue = 0;
        }

        protected override void FetchData()
        {
            // Step 1: Fetch all bills for the given date and transaction type
            _bills = _facade.GetBillsByDate(_reportDate)
                            .Where(b => b.TransactionType.Equals(_transactionType, StringComparison.OrdinalIgnoreCase))
                            .ToList();

            // Step 2: Fetch all bill items for each filtered bill
            foreach (var bill in _bills)
            {
                var items = _facade.GetBillItemsByBillID(bill.BillID);
                _billItems.AddRange(items);
            }
        }

        protected override void ProcessData()
        {
            // Step 1: Summarize items sold and calculate total revenue
            foreach (var billItem in _billItems)
            {
                // Fetch item details
                var item = _facade.GetItemByID(billItem.ItemID);

                if (!_itemSummary.ContainsKey(item.ItemID))
                {
                    _itemSummary[item.ItemID] = (item.Name, item.Code, 0, 0);
                }

                // Update total quantity, total revenue, and revenue for the item
                _itemSummary[item.ItemID] = (
                    _itemSummary[item.ItemID].Name,
                    _itemSummary[item.ItemID].Code,
                    _itemSummary[item.ItemID].TotalQuantity + billItem.Quantity,
                    _itemSummary[item.ItemID].Revenue + billItem.TotalPrice
                );

                // Add to overall total revenue
                _totalRevenue += billItem.TotalPrice;
            }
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
            Console.WriteLine(new string('=', 60));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"========== Total Sales Report for {_reportDate.ToShortDateString()} ({_transactionType}) ==========");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('=', 60));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{"Item Code",-15} {"Item Name",-20} {"Quantity",-10} {"Revenue",-10}");
            Console.WriteLine(new string('-', 60));
            Console.ResetColor();

            foreach (var item in _itemSummary.Values)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{item.Code,-15} {item.Name,-20} {item.TotalQuantity,-10} {"Rs. " + item.Revenue,-10}");
            }

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 60));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Total Revenue: {"Rs. " + _totalRevenue}");
            Console.WriteLine(new string('-', 60));
            Console.ResetColor();
        }
    }
}
