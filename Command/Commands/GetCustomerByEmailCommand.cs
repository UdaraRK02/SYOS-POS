using SYOS_POS.DataGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command.Commands
{
    public class GetCustomerByEmailCommand : ICommand
    {
        private readonly DataGatewayFacade _facade;

        public GetCustomerByEmailCommand(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public void Execute()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Get Customer by Email");
            Console.ResetColor();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            var customer = _facade.GetCustomerByEmail(email);
            if (customer != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Customer ID: {customer.CustomerID} | Name: {customer.Name} | Email: {customer.Email}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Customer with Email {email} not found.");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
