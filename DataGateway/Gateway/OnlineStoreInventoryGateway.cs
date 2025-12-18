using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SYOS_POS.DTO;

namespace SYOS_POS.DataGateway.Gateway
{
    public class OnlineStoreInventoryGateway
    {
        private readonly DatabaseConnection _dbConnection;

        public OnlineStoreInventoryGateway()
        {
            _dbConnection = DatabaseConnection.GetInstance();
        }

        public List<OnlineStoreInventoryDTO> GetAllOnlineStoreInventories()
        {
            List<OnlineStoreInventoryDTO> inventories = new List<OnlineStoreInventoryDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM OnlineStoreInventory";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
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
                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllOnlineStoreInventories: {ex.Message}");
            }
            return inventories;
        }

        public void AddOnlineStoreInventory(OnlineStoreInventoryDTO inventory)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = @"INSERT INTO OnlineStoreInventory (ItemID, StockID, QuantityAvailable) 
                                 VALUES (@ItemID, @StockID, @QuantityAvailable)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ItemID", inventory.ItemID);
                        command.Parameters.AddWithValue("@StockID", inventory.StockID);
                        command.Parameters.AddWithValue("@QuantityAvailable", inventory.QuantityAvailable);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Online Store Inventory Restocked successfully!");
                        else
                        {
                            Console.WriteLine("Failled to restock the Online Store Inventory, no rows were affected.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                        }

                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddOnlineStoreInventory: {ex.Message}");
            }
        }
    }
}
