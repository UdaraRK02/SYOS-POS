using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using SYOS_POS.SYOSSystem.OnlineStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class OnlineLoginCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public OnlineLoginCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== SYOS Online Store Login ===");
            Console.ResetColor();

            Console.Write("Enter Customer Mobile Number or Email Address: ");
            string varMobileEmail = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = Console.ReadLine();  // Directly read the password without masking

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            string phonePattern = @"^\d{10}$";

            var customer = (CustomerDTO)null;

            try
            {
                if (Regex.IsMatch(varMobileEmail, emailPattern))
                {
                    customer = _facade.GetCustomerByEmail(varMobileEmail);
                }
                else if (Regex.IsMatch(varMobileEmail, phonePattern))
                {
                    customer = _facade.GetCustomerByPhoneNumber(varMobileEmail);
                }

                if (customer != null && VerifyPassword(password, customer.Password))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Welcome back, {customer.Name}!");
                    Console.ResetColor();
                    RedirectToOrderManagement(customer);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Invalid login credentials. Press any key to continue...");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error during login: {ex.Message}");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        private void RedirectToOrderManagement(CustomerDTO customer)
        {
            CommandFactory commandFactory = new CommandFactory(_facade);
            var orderManagement = new OnlineOrderManagementSystem(customer, commandFactory);
            orderManagement.Run();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Logged out successfully!");
            Console.ResetColor();
        }

        private bool VerifyPassword(string enteredPassword, string storedPassword)
        {
            // Placeholder comparison, replace with proper hashing verification
            return enteredPassword == storedPassword;
        }
    }
}
