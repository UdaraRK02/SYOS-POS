using SYOS_POS.Builder;
using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class AddBillCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public AddBillCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            try
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== Create New Bill ===");
                Console.ResetColor();

                Console.Write("Enter Customer Mobile Number or Email Address: ");
                string varMobileEmail = Console.ReadLine();

                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                string phonePattern = @"^\d{10}$";

                var customer = (CustomerDTO)null;

                if (Regex.IsMatch(varMobileEmail, emailPattern))
                {
                    customer = _facade.GetCustomerByEmail(varMobileEmail);
                }
                else if (Regex.IsMatch(varMobileEmail, phonePattern))
                {
                    customer = _facade.GetCustomerByPhoneNumber(varMobileEmail);
                }

                if (customer != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Customer found: " + customer.Name);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Customer. Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }

                var billBuilder = new BillBuilder()
                    .SetCustomerID(customer.CustomerID)
                    .SetTransactionType("In-Store");

                decimal totalBillAmount = 0;

                var items = _facade.GetAllItems();

                Console.ForegroundColor = ConsoleColor.Cyan;
                foreach (var Item in items)
                {
                    Console.WriteLine($"Id: {Item.ItemID}, Code: {Item.Code}, Name: {Item.Name}, Price: {Item.Price}, Category: {Item.Category}");
                }
                Console.ResetColor();

                while (true)
                {
                    Console.Write("Enter Item Code to add (or 0 to finish): ");
                    string code = Console.ReadLine();

                    if (code == "0")
                    {
                        break;
                    }

                    var item = _facade.GetItemByCode(code);

                    if (item == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found. Press any key to continue...");
                        Console.ResetColor();
                        Console.ReadKey();
                        continue;
                    }

                    Console.Write("Enter Quantity: ");
                    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid quantity. Press any key to continue...");
                        Console.ResetColor();
                        Console.ReadKey();
                        continue;
                    }

                    var inventories = _facade.GetInStoreInventoriesByItemID(item.ItemID);
                    int totalAvailableQuantity = inventories.Sum(i => i.QuantityOnShelf);

                    if (quantity > totalAvailableQuantity)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Not enough stock available for {item.Name}. Available: {totalAvailableQuantity}, Requested: {quantity}");
                        Console.ResetColor();
                        Console.ReadKey();
                        continue;
                    }

                    billBuilder.AddBillItem(item.ItemID, item.Name, item.Price, quantity);
                    totalBillAmount += item.Price * quantity;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{quantity} units of {item.Name} added to the bill.");
                    Console.ResetColor();
                }

                if (totalBillAmount == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("No items were added to the bill. Press any key to return...");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Total Bill Amount (before discount): {"Rs. " + totalBillAmount}");
                Console.ResetColor();

                Console.Write("Enter Discount Amount (or 0 for none): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal discountAmount) || discountAmount < 0)
                {
                    discountAmount = 0;
                }

                billBuilder.ApplyDiscount(discountAmount);

                // Validate Cash Tendered
                decimal cashTendered;
                do
                {
                    Console.Write("Enter Cash Tendered: ");
                    if (!decimal.TryParse(Console.ReadLine(), out cashTendered) || cashTendered <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid amount. Please enter a valid cash tendered amount.");
                        Console.ResetColor();
                        continue;
                    }

                    if (cashTendered < (totalBillAmount - discountAmount))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Cash tendered cannot be less than the total amount ({"Rs. " + (totalBillAmount - discountAmount)}). Please try again.");
                        Console.ResetColor();
                    }
                } while (cashTendered < (totalBillAmount - discountAmount));

                // Set cash tendered in the bill builder
                billBuilder.SetCashTendered(cashTendered);

                var bill = billBuilder.Build();

                int billID = _facade.AddBill(bill);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Bill created successfully with ID: {billID}");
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
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error creating bill: {ex.Message}");
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }
}
