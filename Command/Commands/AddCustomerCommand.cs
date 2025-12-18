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
    public class AddCustomerCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public AddCustomerCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Add New Customer");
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

            var customer = new CustomerDTO
            {
                Name = name,
                Email = email,
                PhoneNumber = phone,
                Password = "Qwerty@123"
            };

            _facade.AddCustomer(customer);
            //Console.ForegroundColor = ConsoleColor.Green;
            //Console.WriteLine("Customer added successfully.");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
