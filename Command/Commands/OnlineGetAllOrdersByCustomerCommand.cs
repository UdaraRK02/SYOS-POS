using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class OnlineGetAllOrdersByCustomerCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;
        private readonly CustomerDTO _loggedInCustomer;

        public OnlineGetAllOrdersByCustomerCommand(DataGatewayFacade facade, CustomerDTO loggedInCustomer)
        {
            _facade = facade;
            _loggedInCustomer = loggedInCustomer;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== View All Orders ===");
            Console.ResetColor();

            try
            {
                var orders = _facade.GetOnlineBillsByCustomer(_loggedInCustomer);

                if (orders != null && orders.Count > 0)
                {
                    // Table Header
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{"Order ID",-15} {"Order Amount",-20} {"Date",-20}");
                    Console.WriteLine(new string('-', 55));
                    Console.ResetColor();

                    // Display each order in a formatted table
                    foreach (var order in orders)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{order.BillID,-15} {"Rs. " + order.CashTendered,-20} {order.BillDate.ToShortDateString(),-20}");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("No orders found.");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error retrieving orders: {ex.Message}");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nPress any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
