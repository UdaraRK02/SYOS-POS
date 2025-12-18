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
    public class OnlineAddCustomerCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public OnlineAddCustomerCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Register Customer (Online)");
            Console.ResetColor();

            // Name validation
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Name cannot be empty.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // Email validation and duplication check
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, emailPattern))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid email format.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            if (_facade.GetCustomerByEmail(email) != null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("A customer with this email already exists.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // Phone validation and duplication check
            Console.Write("Enter Phone: ");
            string phone = Console.ReadLine();
            string phonePattern = @"^\d{10}$";
            if (string.IsNullOrWhiteSpace(phone) || !Regex.IsMatch(phone, phonePattern))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Phone number must be 10 digits.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            if (_facade.GetCustomerByPhoneNumber(phone) != null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("A customer with this phone number already exists.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // Password validation
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();
            string passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$";
            while (string.IsNullOrWhiteSpace(password) || !Regex.IsMatch(password, passwordPattern))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Password must be at least 8 characters long and include at least one uppercase letter, one lowercase letter, one digit, and one special character.");
                Console.ResetColor();
                Console.ReadKey();
                Console.Write("Enter Password: ");
                password = Console.ReadLine();
            }

            var customer = new CustomerDTO
            {
                Name = name,
                Email = email,
                PhoneNumber = phone,
                Password = password // Consider hashing before storing
            };

            _facade.AddCustomer(customer);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Customer added successfully.");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
