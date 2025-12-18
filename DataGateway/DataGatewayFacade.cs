using SYOS_POS.DataGateway.Gateway;
using SYOS_POS.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.DataGateway
{
    public class DataGatewayFacade
    {
        private readonly BillGateway _billGateway;
        private readonly BillItemGateway _billItemGateway;
        private readonly CustomerGateway _customerGateway;
        private readonly InStoreInventoryGateway _inStoreInventoryGateway;
        private readonly ItemGateway _itemGateway;
        private readonly OnlineStoreInventoryGateway _onlineStoreInventoryGateway;
        private readonly StockGateway _stockGateway;

        public DataGatewayFacade()
        {
            _billGateway = new BillGateway();
            _billItemGateway = new BillItemGateway();
            _customerGateway = new CustomerGateway();
            _inStoreInventoryGateway = new InStoreInventoryGateway();
            _itemGateway = new ItemGateway();
            _onlineStoreInventoryGateway = new OnlineStoreInventoryGateway();
            _stockGateway = new StockGateway();
        }

        // Bill Operations
        public int AddBill(BillDTO bill)
        {
            return _billGateway.AddBill(bill);
        }

        public int AddBillOnline(BillDTO bill)
        {
            return _billGateway.AddBillOnline(bill);
        }

        public BillDTO GetBillByID(int billID)
        {
            return _billGateway.GetBillByID(billID);
        }

        public List<BillDTO> GetAllBills()
        {
            return _billGateway.GetAllBills();
        }

        public List<BillDTO> GetOnlineBillsByCustomer(CustomerDTO customer)
        {
            return _billGateway.GetOnlineBillsByCustomer(customer);
        }

        public List<BillDTO> GetBillsByDate(DateTime date)
        {
            return _billGateway.GetBillsByDate(date);
        }

        // BillItem Operations
        public void AddBillItem(BillItemDTO billItem)
        {
            _billItemGateway.AddBillItem(billItem);
        }

        public List<BillItemDTO> GetBillItemsByBillID(int billID)
        {
            return _billItemGateway.GetBillItemsByBillID(billID);
        }

        // Customer Operations
        public void AddCustomer(CustomerDTO customer)
        {
            _customerGateway.AddCustomer(customer);
        }

        public CustomerDTO GetCustomerByEmail(string email)
        {
            return _customerGateway.GetCustomerByEmail(email);
        }

        public CustomerDTO GetCustomerByPhoneNumber(string phone)
        {
            return _customerGateway.GetCustomerByPhoneNumber(phone);
        }

        public CustomerDTO GetCustomerById(int id)
        {
            return _customerGateway.GetCustomerById(id);
        }

        // Item Operations
        public void AddItem(ItemDTO item)
        {
            _itemGateway.AddItem(item);
        }

        public ItemDTO GetItemByCode(string code)
        {
            return _itemGateway.GetItemByCode(code);
        }

        public ItemDTO GetItemByID(int id)
        {
            return _itemGateway.GetItemByID(id);
        }

        public List<ItemDTO> GetAllItems()
        {
            return _itemGateway.GetAllItems();
        }

        public void UpdateItem(ItemDTO item)
        {
            _itemGateway.UpdateItem(item);
        }

        // Stock Operations
        public void AddStock(StockDTO stock)
        {
            _stockGateway.AddStock(stock);
        }

        public List<StockDTO> GetAllStocks()
        {
            return _stockGateway.GetAllStocks();
        }

        public List<StockDTO> GetStocksByItemID(int itemId)
        {
            return _stockGateway.GetStocksByItemID(itemId);
        }

        public void ReduceStockQuantity(int stockID, int newQuantity)
        {
            _stockGateway.ReduceStockQuantity(stockID, newQuantity);
        }

        // InStoreInventory Operations
        public void AddInStoreInventory(InStoreInventoryDTO inventory)
        {
            _inStoreInventoryGateway.AddInStoreInventory(inventory);
        }

        public List<InStoreInventoryDTO> GetAllInStoreInventories()
        {
            return _inStoreInventoryGateway.GetAllInStoreInventories();
        }

        public List<InStoreInventoryDTO> GetInStoreInventoriesByItemID(int itemId)
        {
            return _inStoreInventoryGateway.GetInStoreInventoriesByItemID(itemId);
        }

        public void ReduceInStoreInventoryQuantity(int inventoryID, int newQuantity)
        {
            _inStoreInventoryGateway.ReduceInStoreInventoryQuantity(inventoryID, newQuantity);
        }

        // OnlineStoreInventory Operations
        public void AddOnlineStoreInventory(OnlineStoreInventoryDTO inventory)
        {
            _onlineStoreInventoryGateway.AddOnlineStoreInventory(inventory);
        }

        public List<OnlineStoreInventoryDTO> GetAllOnlineStoreInventories()
        {
            return _onlineStoreInventoryGateway.GetAllOnlineStoreInventories();
        }
    }
}
