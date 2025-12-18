using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GetBillByIDCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GetBillByIDCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== View Bill by ID ===");
            Console.ResetColor();

            Console.Write("Enter Bill ID: ");
            if (!int.TryParse(Console.ReadLine(), out int billID))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid Bill ID. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var bill = _facade.GetBillByID(billID);

            if (bill == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Bill not found. Press any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // Fetch customer details
            var customer = _facade.GetCustomerById(bill.CustomerID);

            // Fetch bill items
            var billItems = _facade.GetBillItemsByBillID(billID);

            // Fetch item details for each bill item
            var detailedBillItems = billItems.Select(billItem =>
            {
                var item = _facade.GetItemByID(billItem.ItemID);
                return new
                {
                    ItemName = item?.Name ?? "Unknown Item",
                    Quantity = billItem.Quantity,
                    TotalPrice = billItem.TotalPrice,
                    UnitPrice = item?.Price ?? 0
                };
            }).ToList();

            // Calculate total amount before discount
            decimal totalBeforeDiscount = detailedBillItems.Sum(item => item.TotalPrice);
            decimal discountApplied = bill.DiscountApplied ?? 0;
            decimal finalAmount = totalBeforeDiscount - discountApplied;

            // Display the bill header
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"  
╔═╗╦ ╦╔═╗╔═╗  ╔═╗╔╦╗╔═╗╦═╗╔═╗
╚═╗╚╦╝║ ║╚═╗  ╚═╗ ║ ║ ║╠╦╝║╣ 
╚═╝ ╩ ╚═╝╚═╝  ╚═╝ ╩ ╚═╝╩╚═╚═╝
");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Bill ID: {bill.BillID,-10} Date: {bill.BillDate.ToShortDateString(),-10}");
            Console.WriteLine($"Customer: {customer?.Name ?? "Unknown Customer"}");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(new string('-', 50));
            Console.ResetColor();

            // Display bill items
            Console.WriteLine($"{"Item",-20} {"Qty",-5} {"Unit Price",-15} {"Total",-15}");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(new string('-', 50));
            Console.ResetColor();

            foreach (var item in detailedBillItems)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{item.ItemName,-20} {item.Quantity,-5} {"Rs. " + item.UnitPrice,-15} {"Rs. " + item.TotalPrice,-15}");
            }

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(new string('-', 50));

            // Display bill totals
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"Total (Before Discount):",-30} {"Rs. " + totalBeforeDiscount,15}");
            Console.WriteLine($"{"Discount Applied:",-30} {"Rs. " + discountApplied,15}");
            Console.WriteLine($"{"Total Amount (After Discount):",-30} {"Rs. " + finalAmount,15}");
            Console.WriteLine($"{"Cash Tendered:",-30} {"Rs. " + (bill.CashTendered ?? 0),15}");
            Console.WriteLine($"{"Change Returned:",-30} {"Rs. " + (bill.ChangeReturned ?? 0),15}");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(new string('-', 50));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Thank you for shopping with us!");
            Console.ResetColor();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
