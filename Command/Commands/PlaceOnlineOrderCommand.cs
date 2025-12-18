using SYOS_POS.Builder;
using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class PlaceOnlineOrderCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;
        private readonly CustomerDTO _loggedInCustomer;

        public PlaceOnlineOrderCommand(DataGatewayFacade facade, CustomerDTO loggedInCustomer)
        {
            _facade = facade;
            _loggedInCustomer = loggedInCustomer;
        }

        public void Execute()
        {
            try
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== Place Online Order ===");
                Console.ResetColor();

                if (_loggedInCustomer == null)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("No customer is logged in. Please log in to place an order.");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Welcome, {_loggedInCustomer.Name}!");
                Console.ResetColor();

                var onlineInventories = _facade.GetAllOnlineStoreInventories();
                if (onlineInventories.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("No items available in the online store. Press any key to return...");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n=== Available Items in Online Store ===");
                Console.ResetColor();
                var groupedInventories = onlineInventories
                    .GroupBy(i => i.ItemID)
                    .Select(g => new
                    {
                        ItemID = g.Key,
                        TotalQuantityAvailable = g.Sum(i => i.QuantityAvailable)
                    })
                    .ToList();

                foreach (var groupedItem in groupedInventories)
                {
                    var item = _facade.GetItemByID(groupedItem.ItemID);
                    Console.WriteLine($"Id: {item.ItemID}, Code: {item.Code}, Name: {item.Name}, Price: {item.Price}, Total Quantity Available: {groupedItem.TotalQuantityAvailable}");
                }

                var billBuilder = new BillBuilder()
                    .SetCustomerID(_loggedInCustomer.CustomerID)
                    .SetTransactionType("Online");

                decimal totalBillAmount = 0;

                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("\nEnter Item Code to add (or 0 to finish): ");
                    Console.ResetColor();
                    string code = Console.ReadLine();

                    if (code == "0")
                    {
                        break;
                    }

                    var item = _facade.GetItemByCode(code);

                    if (item == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Item not found. Press any key to continue...");
                        Console.ResetColor();
                        Console.ReadKey();
                        continue;
                    }

                    var inventoryForItem = groupedInventories.FirstOrDefault(g => g.ItemID == item.ItemID);

                    if (inventoryForItem == null || inventoryForItem.TotalQuantityAvailable <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"Item {item.Name} is out of stock in the online store. Press any key to continue...");
                        Console.ResetColor();
                        Console.ReadKey();
                        continue;
                    }

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("Enter Quantity: ");
                    Console.ResetColor();
                    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Invalid quantity. Press any key to continue...");
                        Console.ResetColor();
                        Console.ReadKey();
                        continue;
                    }

                    if (quantity > inventoryForItem.TotalQuantityAvailable)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"Not enough stock available for {item.Name}. Available: {inventoryForItem.TotalQuantityAvailable}, Requested: {quantity}");
                        Console.ResetColor();
                        Console.ReadKey();
                        continue;
                    }

                    // Add to the bill
                    billBuilder.AddBillItem(item.ItemID, item.Name, item.Price, quantity);
                    totalBillAmount += item.Price * quantity;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Added {quantity} units of {item.Name} to the bill.");
                    Console.ResetColor();
                }

                if (totalBillAmount == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("No items were added to the order. Press any key to return...");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n=== Order Summary ===");
                Console.ResetColor();
                Console.WriteLine($"Customer: {_loggedInCustomer.Name}");
                Console.WriteLine($"Total Bill Amount: {"Rs. " + totalBillAmount}");

                // Create and add the bill
                var bill = billBuilder
                    .ApplyDiscount(0)
                    .SetCashTendered(totalBillAmount) // Use total bill amount as cash tendered
                    .Build();

                int billID = _facade.AddBillOnline(bill);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Order placed successfully with Bill ID: {billID}");
                Console.ResetColor();

                Console.Clear();

                if (bill == null)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Bill not found. Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }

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
                Console.WriteLine($"Bill ID: {billID,-10} Date: {bill.BillDate.ToShortDateString(),-10}");
                Console.WriteLine($"Customer: {_loggedInCustomer?.Name ?? "Unknown Customer"}");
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
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error placing order: {ex.Message}");
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }
}
