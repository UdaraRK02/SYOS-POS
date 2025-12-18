using SYOS_POS.Command.Commands;
using SYOS_POS.DataGateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command
{
    public class CommandFactory
    {
        private readonly DataGatewayFacade _facade;

        public CommandFactory(DataGatewayFacade facade)
        {
            _facade = facade;
        }

        public virtual ICommand CreateCommand(String commandType)
        {
            return commandType switch
            {
                CommandType.ADD_ITEM => new AddItemCommand(_facade),
                CommandType.GET_ITEM_BY_CODE => new GetItemByCodeCommand(_facade),
                CommandType.GET_ALL_ITEMS => new GetAllItemsCommand(_facade),
                CommandType.UPDATE_ITEM => new UpdateItemCommand(_facade),
                CommandType.ADD_STOCK => new AddStockCommand(_facade),
                CommandType.GET_ALL_STOCKS => new GetAllStocksCommand(_facade),
                CommandType.GET_STOCK_BY_ITEM_ID => new GetStocksByItemIDCommand(_facade),
                CommandType.ADD_INSTORE_INVENTORY => new AddInStoreInventoryCommand(_facade),
                CommandType.GET_ALL_INSTORE_INVENTORIES => new GetAllInStoreInventoriesCommand(_facade),
                CommandType.ADD_ONLINE_INVENTORY => new AddOnlineInventoryCommand(_facade),
                CommandType.GET_ALL_ONLINE_INVENTORIES => new GetAllOnlineInventoriesCommand(_facade),
                CommandType.ADD_CUSTOMER => new AddCustomerCommand(_facade),
                CommandType.GET_CUSTOMER_BY_EMAIL => new GetCustomerByEmailCommand(_facade),
                CommandType.GET_CUSTOMER_BY_PHONE => new GetCustomerByPhoneCommand(_facade),
                CommandType.ADD_BILL => new AddBillCommand(_facade),
                CommandType.GET_BILL_BY_ID => new GetBillByIDCommand(_facade),
                CommandType.ONLINE_ADD_CUSTOMER => new OnlineAddCustomerCommand(_facade),
                CommandType.ONLINE_LOG_IN => new OnlineLoginCommand(_facade),
                CommandType.GENERATE_TOTAL_SALES_REPORT => new GenerateTotalSalesReportCommand(_facade),
                CommandType.GENERATE_ITEM_RESHELVE_REPORT => new GenerateReshelveReportCommand(_facade),
                CommandType.GENERATE_STOCK_REORDER_REPORT => new GenerateReorderLevelReportCommand(_facade),
                CommandType.GENERATE_AVAILABLE_STOCK_REPORT => new GenerateStockReportCommand(_facade),
                CommandType.GENERATE_ALL_BILL_REPORT => new GenerateBillReportCommand(_facade),
                _ => new NullCommand()
            };
        }

        public ICommand CreateCommand(String commandType, CustomerDTO loggedInCustomer)
        {
            return commandType switch
            {
                CommandType.ONLINE_PLACE_ORDER_BY_CUSTOMER => new PlaceOnlineOrderCommand(_facade, loggedInCustomer),
                CommandType.ONLINE_GET_ORDERS_BY_CUSTOMER => new OnlineGetAllOrdersByCustomerCommand(_facade, loggedInCustomer),
                _ => new NullCommand()
            };
        }
    }
}
