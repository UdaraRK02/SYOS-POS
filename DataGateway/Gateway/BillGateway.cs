using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SYOS_POS.DTO;

namespace SYOS_POS.DataGateway.Gateway
{
    public class BillGateway
    {
        private readonly DatabaseConnection _dbConnection;

        public BillGateway()
        {
            _dbConnection = DatabaseConnection.GetInstance();
        }

        public int AddBill(BillDTO bill)
        {
            int newBillID;
            SqlConnection connection = null;

            try
            {
                connection = _dbConnection.GetConnection();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Add Bill to the database
                    string billQuery = @"INSERT INTO Bill (CustomerID, BillDate, TransactionType, TotalAmount, CashTendered, ChangeReturned, DiscountApplied)
                         OUTPUT INSERTED.BillID
                         VALUES (@CustomerID, @BillDate, @TransactionType, @TotalAmount, @CashTendered, @ChangeReturned, @DiscountApplied)";
                    using (SqlCommand billCommand = new SqlCommand(billQuery, connection, transaction))
                    {
                        billCommand.Parameters.AddWithValue("@CustomerID", bill.CustomerID);
                        billCommand.Parameters.AddWithValue("@BillDate", bill.BillDate);
                        billCommand.Parameters.AddWithValue("@TransactionType", bill.TransactionType);
                        billCommand.Parameters.AddWithValue("@TotalAmount", bill.TotalAmount);
                        billCommand.Parameters.AddWithValue("@CashTendered", bill.CashTendered.HasValue ? bill.CashTendered.Value : DBNull.Value);
                        billCommand.Parameters.AddWithValue("@ChangeReturned", bill.ChangeReturned.HasValue ? bill.ChangeReturned.Value : DBNull.Value);
                        billCommand.Parameters.AddWithValue("@DiscountApplied", bill.DiscountApplied.HasValue ? bill.DiscountApplied.Value : DBNull.Value);

                        newBillID = (int)billCommand.ExecuteScalar();

                        if (newBillID > 0)
                            Console.WriteLine("Bill added successfully, BillID: " + newBillID);
                        else
                            Console.WriteLine("Failed to add the bill, no rows were affected.");
                    }

                    // Add BillItems to the database
                    string billItemQuery = @"INSERT INTO BillItem (BillID, ItemID, Quantity, TotalPrice) 
                             VALUES (@BillID, @ItemID, @Quantity, @TotalPrice)";
                    foreach (var billItem in bill.BillItems)
                    {
                        using (SqlCommand billItemCommand = new SqlCommand(billItemQuery, connection, transaction))
                        {
                            billItemCommand.Parameters.AddWithValue("@BillID", newBillID);
                            billItemCommand.Parameters.AddWithValue("@ItemID", billItem.ItemID);
                            billItemCommand.Parameters.AddWithValue("@Quantity", billItem.Quantity);
                            billItemCommand.Parameters.AddWithValue("@TotalPrice", billItem.TotalPrice);

                            int billItemRowsAffected = billItemCommand.ExecuteNonQuery();

                            if (billItemRowsAffected > 0)
                                Console.WriteLine($"BillItem added successfully for ItemID: {billItem.ItemID}");
                            else
                                Console.WriteLine($"Failed to add BillItem for ItemID: {billItem.ItemID}, no rows were affected.");
                        }

                        // Fetch inventories for the sold item
                        List<InStoreInventoryDTO> inventories = new List<InStoreInventoryDTO>();
                        string inventoryFetchQuery = "SELECT * FROM InStoreInventory WHERE ItemID = @ItemID";
                        using (SqlCommand inventoryFetchCommand = new SqlCommand(inventoryFetchQuery, connection, transaction))
                        {
                            inventoryFetchCommand.Parameters.AddWithValue("@ItemID", billItem.ItemID);

                            using (SqlDataReader reader = inventoryFetchCommand.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    inventories.Add(new InStoreInventoryDTO
                                    {
                                        InventoryID = reader.GetInt32(reader.GetOrdinal("InventoryID")),
                                        ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                                        StockID = reader.GetInt32(reader.GetOrdinal("StockID")),
                                        QuantityOnShelf = reader.GetInt32(reader.GetOrdinal("QuantityOnShelf"))
                                    });
                                }
                            }
                        }

                        // Reduce inventory quantities
                        int remainingQuantityToDeduct = billItem.Quantity;
                        foreach (var inventory in inventories.OrderBy(i => i.InventoryID)) // Deduct from oldest inventory first
                        {
                            if (remainingQuantityToDeduct <= 0)
                                break;

                            if (inventory.QuantityOnShelf <= 0)
                                continue;

                            int deductQuantity = Math.Min(remainingQuantityToDeduct, inventory.QuantityOnShelf);

                            string inventoryUpdateQuery = "UPDATE InStoreInventory SET QuantityOnShelf = @QuantityOnShelf WHERE InventoryID = @InventoryID";
                            using (SqlCommand inventoryCommand = new SqlCommand(inventoryUpdateQuery, connection, transaction))
                            {
                                inventoryCommand.Parameters.AddWithValue("@QuantityOnShelf", inventory.QuantityOnShelf - deductQuantity);
                                inventoryCommand.Parameters.AddWithValue("@InventoryID", inventory.InventoryID);

                                int inventoryRowsAffected = inventoryCommand.ExecuteNonQuery();

                                if (inventoryRowsAffected > 0)
                                    Console.WriteLine($"Reduced {deductQuantity} units from Inventory ID {inventory.InventoryID}");
                                else
                                    Console.WriteLine($"Failed to reduce inventory for Inventory ID {inventory.InventoryID}");

                                remainingQuantityToDeduct -= deductQuantity;
                            }
                        }

                        if (remainingQuantityToDeduct > 0)
                        {
                            Console.WriteLine($"Not enough inventory available to fulfill the quantity for ItemID: {billItem.ItemID}. Remaining: {remainingQuantityToDeduct}");
                        }
                    }

                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddBill: {ex.Message}");
                throw;
            }

            return newBillID;
        }

        public int AddBillOnline(BillDTO bill)
        {
            int newBillID;
            SqlConnection connection = null;

            try
            {
                connection = _dbConnection.GetConnection();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Add Bill to the database
                    string billQuery = @"INSERT INTO Bill (CustomerID, BillDate, TransactionType, TotalAmount, CashTendered, ChangeReturned, DiscountApplied)
                         OUTPUT INSERTED.BillID
                         VALUES (@CustomerID, @BillDate, @TransactionType, @TotalAmount, @CashTendered, @ChangeReturned, @DiscountApplied)";
                    using (SqlCommand billCommand = new SqlCommand(billQuery, connection, transaction))
                    {
                        billCommand.Parameters.AddWithValue("@CustomerID", bill.CustomerID);
                        billCommand.Parameters.AddWithValue("@BillDate", bill.BillDate);
                        billCommand.Parameters.AddWithValue("@TransactionType", bill.TransactionType);
                        billCommand.Parameters.AddWithValue("@TotalAmount", bill.TotalAmount);
                        billCommand.Parameters.AddWithValue("@CashTendered", bill.CashTendered.HasValue ? bill.CashTendered.Value : DBNull.Value);
                        billCommand.Parameters.AddWithValue("@ChangeReturned", bill.ChangeReturned.HasValue ? bill.ChangeReturned.Value : DBNull.Value);
                        billCommand.Parameters.AddWithValue("@DiscountApplied", DBNull.Value); // Online orders have no discount

                        newBillID = (int)billCommand.ExecuteScalar();

                        if (newBillID > 0)
                            Console.WriteLine("Bill added successfully, BillID: " + newBillID);
                        else
                            Console.WriteLine("Failed to add the bill, no rows were affected.");
                    }

                    // Add BillItems to the database
                    string billItemQuery = @"INSERT INTO BillItem (BillID, ItemID, Quantity, TotalPrice) 
                             VALUES (@BillID, @ItemID, @Quantity, @TotalPrice)";
                    foreach (var billItem in bill.BillItems)
                    {
                        using (SqlCommand billItemCommand = new SqlCommand(billItemQuery, connection, transaction))
                        {
                            billItemCommand.Parameters.AddWithValue("@BillID", newBillID);
                            billItemCommand.Parameters.AddWithValue("@ItemID", billItem.ItemID);
                            billItemCommand.Parameters.AddWithValue("@Quantity", billItem.Quantity);
                            billItemCommand.Parameters.AddWithValue("@TotalPrice", billItem.TotalPrice);

                            int billItemRowsAffected = billItemCommand.ExecuteNonQuery();

                            if (billItemRowsAffected > 0)
                                Console.WriteLine($"BillItem added successfully for ItemID: {billItem.ItemID}");
                            else
                                Console.WriteLine($"Failed to add BillItem for ItemID: {billItem.ItemID}, no rows were affected.");
                        }

                        // Fetch inventories for the sold item in the online store
                        List<OnlineStoreInventoryDTO> inventories = new List<OnlineStoreInventoryDTO>();
                        string inventoryFetchQuery = "SELECT * FROM OnlineStoreInventory WHERE ItemID = @ItemID";
                        using (SqlCommand inventoryFetchCommand = new SqlCommand(inventoryFetchQuery, connection, transaction))
                        {
                            inventoryFetchCommand.Parameters.AddWithValue("@ItemID", billItem.ItemID);

                            using (SqlDataReader reader = inventoryFetchCommand.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    inventories.Add(new OnlineStoreInventoryDTO
                                    {
                                        InventoryID = reader.GetInt32(reader.GetOrdinal("InventoryID")),
                                        ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                                        StockID = reader.GetInt32(reader.GetOrdinal("StockID")),
                                        QuantityAvailable = reader.GetInt32(reader.GetOrdinal("QuantityAvailable"))
                                    });
                                }
                            }
                        }

                        // Reduce inventory quantities from the online store
                        int remainingQuantityToDeduct = billItem.Quantity;
                        foreach (var inventory in inventories.OrderBy(i => i.InventoryID)) // Deduct from oldest inventory first
                        {
                            if (remainingQuantityToDeduct <= 0)
                                break;

                            if (inventory.QuantityAvailable <= 0)
                                continue;

                            int deductQuantity = Math.Min(remainingQuantityToDeduct, inventory.QuantityAvailable);

                            string inventoryUpdateQuery = "UPDATE OnlineStoreInventory SET QuantityAvailable = @QuantityAvailable WHERE InventoryID = @InventoryID";
                            using (SqlCommand inventoryCommand = new SqlCommand(inventoryUpdateQuery, connection, transaction))
                            {
                                inventoryCommand.Parameters.AddWithValue("@QuantityAvailable", inventory.QuantityAvailable - deductQuantity);
                                inventoryCommand.Parameters.AddWithValue("@InventoryID", inventory.InventoryID);

                                int inventoryRowsAffected = inventoryCommand.ExecuteNonQuery();

                                if (inventoryRowsAffected > 0)
                                    Console.WriteLine($"Reduced {deductQuantity} units from Online Inventory ID {inventory.InventoryID}");
                                else
                                    Console.WriteLine($"Failed to reduce inventory for Online Inventory ID {inventory.InventoryID}");

                                remainingQuantityToDeduct -= deductQuantity;
                            }
                        }

                        if (remainingQuantityToDeduct > 0)
                        {
                            Console.WriteLine($"Not enough online inventory available to fulfill the quantity for ItemID: {billItem.ItemID}. Remaining: {remainingQuantityToDeduct}");
                        }
                    }

                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddBillOnline: {ex.Message}");
                throw;
            }

            return newBillID;
        }

        public List<BillDTO> GetAllBills()
        {
            List<BillDTO> bills = new List<BillDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM Bill";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bills.Add(new BillDTO
                                {
                                    BillID = reader.GetInt32(reader.GetOrdinal("BillID")),
                                    CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                                    BillDate = reader.GetDateTime(reader.GetOrdinal("BillDate")),
                                    TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
                                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                                    CashTendered = reader.IsDBNull(reader.GetOrdinal("CashTendered")) ? null : reader.GetDecimal(reader.GetOrdinal("CashTendered")),
                                    ChangeReturned = reader.IsDBNull(reader.GetOrdinal("ChangeReturned")) ? null : reader.GetDecimal(reader.GetOrdinal("ChangeReturned")),
                                    DiscountApplied = reader.IsDBNull(reader.GetOrdinal("DiscountApplied")) ? null : reader.GetDecimal(reader.GetOrdinal("DiscountApplied"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllBills: {ex.Message}");
                throw;
            }
            return bills;
        }

        public List<BillDTO> GetOnlineBillsByCustomer(CustomerDTO customer)
        {
            List<BillDTO> bills = new List<BillDTO>();

            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM Bill WHERE CustomerID = @CustomerID AND TransactionType = @TransactionType";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters for CustomerID and TransactionType
                        command.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
                        command.Parameters.AddWithValue("@TransactionType", "Online");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bills.Add(new BillDTO
                                {
                                    BillID = reader.GetInt32(reader.GetOrdinal("BillID")),
                                    CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                                    BillDate = reader.GetDateTime(reader.GetOrdinal("BillDate")),
                                    TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
                                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                                    CashTendered = reader.IsDBNull(reader.GetOrdinal("CashTendered")) ? null : reader.GetDecimal(reader.GetOrdinal("CashTendered")),
                                    ChangeReturned = reader.IsDBNull(reader.GetOrdinal("ChangeReturned")) ? null : reader.GetDecimal(reader.GetOrdinal("ChangeReturned")),
                                    DiscountApplied = reader.IsDBNull(reader.GetOrdinal("DiscountApplied")) ? null : reader.GetDecimal(reader.GetOrdinal("DiscountApplied"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBillsByCustomer: {ex.Message}");
                throw;
            }

            return bills;
        }

        public BillDTO GetBillByID(int billID)
        {
            BillDTO bill = null;
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM Bill WHERE BillID = @BillID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BillID", billID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bill = new BillDTO
                                {
                                    BillID = reader.GetInt32(reader.GetOrdinal("BillID")),
                                    CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                                    BillDate = reader.GetDateTime(reader.GetOrdinal("BillDate")),
                                    TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
                                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                                    CashTendered = reader.IsDBNull(reader.GetOrdinal("CashTendered")) ? null : reader.GetDecimal(reader.GetOrdinal("CashTendered")),
                                    ChangeReturned = reader.IsDBNull(reader.GetOrdinal("ChangeReturned")) ? null : reader.GetDecimal(reader.GetOrdinal("ChangeReturned")),
                                    DiscountApplied = reader.IsDBNull(reader.GetOrdinal("DiscountApplied")) ? null : reader.GetDecimal(reader.GetOrdinal("DiscountApplied"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBillByID: {ex.Message}");
                throw;
            }
            return bill;
        }

        public List<BillDTO> GetBillsByDate(DateTime date)
        {
            List<BillDTO> bills = new List<BillDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM Bill WHERE CAST(BillDate AS DATE) = @BillDate";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BillDate", date.Date); // Use only the date part of the DateTime

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bills.Add(new BillDTO
                                {
                                    BillID = reader.GetInt32(reader.GetOrdinal("BillID")),
                                    CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                                    BillDate = reader.GetDateTime(reader.GetOrdinal("BillDate")),
                                    TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
                                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                                    CashTendered = reader.IsDBNull(reader.GetOrdinal("CashTendered")) ? null : reader.GetDecimal(reader.GetOrdinal("CashTendered")),
                                    ChangeReturned = reader.IsDBNull(reader.GetOrdinal("ChangeReturned")) ? null : reader.GetDecimal(reader.GetOrdinal("ChangeReturned")),
                                    DiscountApplied = reader.IsDBNull(reader.GetOrdinal("DiscountApplied")) ? null : reader.GetDecimal(reader.GetOrdinal("DiscountApplied"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBillsByDate: {ex.Message}");
                throw;
            }
            return bills;
        }
    }
}
