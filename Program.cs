using SYOS_POS.DataGateway;
using SYOS_POS.SYOSSystem.SubSystems;
using SYOS_POS.SYOSSystem;
using SYOS_POS.Command;
using SYOS_POS.SYOSSystem.OnlineStore;

internal class Program
{
    static void Main(string[] args)
    {
        // Initialize dependencies
        DataGatewayFacade dataGatewayFacade = new DataGatewayFacade();
        CommandFactory commandFactory = new CommandFactory(dataGatewayFacade);

        CustomerManagementSystem customerManagement = new CustomerManagementSystem(commandFactory);
        ItemManagementSystem itemManagement = new ItemManagementSystem(commandFactory);
        StockManagementSystem stockManagement = new StockManagementSystem(commandFactory);
        InventoryManagementSystem inventoryManagement = new InventoryManagementSystem(commandFactory);
        BillManagementSystem billManagement = new BillManagementSystem(commandFactory);
        OnlineStoreManagementSystem onlineStoreManagement = new OnlineStoreManagementSystem(commandFactory);
        ReportGenerationSystem reportGenerationSystem = new ReportGenerationSystem(commandFactory);

        bool running = true;

        while (running)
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
            Console.WriteLine(new string('=', 30));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========= Main Menu ==========");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('=', 30));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[1] Customer Management");
            Console.WriteLine("[2] Item Management");
            Console.WriteLine("[3] Stock Management");
            Console.WriteLine("[4] Inventory Management");
            Console.WriteLine("[5] Bill Management");
            Console.WriteLine("[6] Online Store");
            Console.WriteLine("[7] Generate Reports");
            Console.WriteLine("[0] Exit");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 30));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Choose an option: ");
            Console.ResetColor();

            string choice = Console.ReadLine();

            switch (choice)
            {
                case CommandType.CUSTOMER_MANAGEMENT:
                    RedirectToSubsystem(customerManagement);
                    break;
                case CommandType.ITEM_MANAGEMENT:
                    RedirectToSubsystem(itemManagement);
                    break;
                case CommandType.STOCK_MANAGEMENT:
                    RedirectToSubsystem(stockManagement);
                    break;
                case CommandType.INVENTORY_MANAGEMENT:
                    RedirectToSubsystem(inventoryManagement);
                    break;
                case CommandType.NEW_BILL:
                    RedirectToSubsystem(billManagement);
                    break;
                case CommandType.ONLINE_STORE:
                    RedirectToSubsystem(onlineStoreManagement);
                    break;
                case CommandType.REPORT_GENERATION:
                    RedirectToSubsystem(reportGenerationSystem);
                    break;
                case CommandType.EXIT:
                    running = false;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void RedirectToSubsystem(ISubsystem subsystem)
    {
        subsystem.Run();
    }
}
