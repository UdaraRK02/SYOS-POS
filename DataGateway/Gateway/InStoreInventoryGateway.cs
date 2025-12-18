using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SYOS_POS.DTO;

namespace SYOS_POS.DataGateway.Gateway
{
    public class InStoreInventoryGateway
    {
        private readonly DatabaseConnection _dbConnection;

        public InStoreInventoryGateway()
        {
            _dbConnection = DatabaseConnection.GetInstance();
        }

        public List<InStoreInventoryDTO> GetAllInStoreInventories()
        {
            List<InStoreInventoryDTO> inventories = new List<InStoreInventoryDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM InStoreInventory";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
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
                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllInStoreInventories: {ex.Message}");
                throw;
            }
            return inventories;
        }

        public void AddInStoreInventory(InStoreInventoryDTO inventory)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = @"INSERT INTO InStoreInventory (ItemID, StockID, QuantityOnShelf) 
                                 VALUES (@ItemID, @StockID, @QuantityOnShelf)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ItemID", inventory.ItemID);
                        command.Parameters.AddWithValue("@StockID", inventory.StockID);
                        command.Parameters.AddWithValue("@QuantityOnShelf", inventory.QuantityOnShelf);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Shelf Restocked successfully!");
                        else
                            Console.WriteLine("Failled to restock the Shelf, no rows were affected.");

                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddInStoreInventory: {ex.Message}");
                throw;
            }
        }

        public List<InStoreInventoryDTO> GetInStoreInventoriesByItemID(int itemId)
        {
            List<InStoreInventoryDTO> inventories = new List<InStoreInventoryDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM InStoreInventory WHERE ItemID = @ItemID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ItemID", itemId);

                        using (SqlDataReader reader = command.ExecuteReader())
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
                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetInStoreInventoriesByItemID: {ex.Message}");
                throw;
            }
            return inventories;
        }

        public void ReduceInStoreInventoryQuantity(int inventoryID, int newQuantity)
        {
            try
            {
                string query = "UPDATE InStoreInventory SET QuantityOnShelf = @QuantityOnShelf WHERE InventoryID = @InventoryID";

                using (SqlCommand command = new SqlCommand(query, _dbConnection.GetConnection()))
                {
                    command.Parameters.AddWithValue("@QuantityOnShelf", newQuantity);
                    command.Parameters.AddWithValue("@InventoryID", inventoryID);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        Console.WriteLine($"Inventory ID {inventoryID} updated with new quantity on shelf: {newQuantity}");
                    else
                        Console.WriteLine("Failed to reduce the inventory, no rows were affected.");

                    _dbConnection.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating inventory quantity: {ex.Message}");
                throw;
            }
        }
    }
}
