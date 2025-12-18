using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.Command
{
    public static class CommandType
    {
        public const String EXIT = "0";

        public const String CUSTOMER_MANAGEMENT = "1";
        public const String ITEM_MANAGEMENT = "2";
        public const String STOCK_MANAGEMENT = "3";
        public const String INVENTORY_MANAGEMENT = "4";
        public const String NEW_BILL = "5";
        public const String ONLINE_STORE = "6";
        public const String REPORT_GENERATION = "7";

        public const String ADD_ITEM = "11";
        public const String GET_ITEM_BY_CODE = "12";
        public const String GET_ALL_ITEMS = "13";
        public const String UPDATE_ITEM = "14";

        public const String ADD_STOCK = "21";
        public const String GET_ALL_STOCKS = "22";
        public const String GET_STOCK_BY_ITEM_ID = "23";

        public const String ADD_INSTORE_INVENTORY = "31";
        public const String GET_ALL_INSTORE_INVENTORIES = "32";
        public const String ADD_ONLINE_INVENTORY = "33";
        public const String GET_ALL_ONLINE_INVENTORIES = "34";

        public const String ADD_CUSTOMER = "41";
        public const String GET_CUSTOMER_BY_EMAIL = "42";
        public const String GET_CUSTOMER_BY_PHONE = "43";

        public const String ADD_BILL = "51";
        public const String GET_BILL_BY_ID = "52";

        public const String ONLINE_ADD_CUSTOMER = "61";
        public const String ONLINE_LOG_IN = "62";

        public const String ONLINE_PLACE_ORDER_BY_CUSTOMER = "71";
        public const String ONLINE_GET_ORDERS_BY_CUSTOMER = "72";

        public const String GENERATE_TOTAL_SALES_REPORT = "81";
        public const String GENERATE_ITEM_RESHELVE_REPORT = "82";
        public const String GENERATE_STOCK_REORDER_REPORT = "83";
        public const String GENERATE_AVAILABLE_STOCK_REPORT = "84";
        public const String GENERATE_ALL_BILL_REPORT = "85";
    }
}
