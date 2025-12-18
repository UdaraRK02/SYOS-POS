using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SYOS_POS.DTO;

namespace SYOS_POS.DataGateway.Gateway
{
    public class StockGateway
    {
        private readonly DatabaseConnection _dbConnection;

        public StockGateway()
        {
            _dbConnection = DatabaseConnection.GetInstance();
        }

        public List<StockDTO> GetAllStocks()
        {
            List<StockDTO> stocks = new List<StockDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM Stock";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                stocks.Add(new StockDTO
                                {
                                    StockID = reader.GetInt32(reader.GetOrdinal("StockID")),
                                    ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                                    BatchCode = reader.GetString(reader.GetOrdinal("BatchCode")),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("PurchaseDate")),
                                    ExpiryDate = reader.GetDateTime(reader.GetOrdinal("ExpiryDate"))
                                });
                            }
                        }
                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllStocks: {ex.Message}");
                throw;
            }
            return stocks;
        }

        public void AddStock(StockDTO stock)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = @"INSERT INTO Stock (ItemID, BatchCode, Quantity, PurchaseDate, ExpiryDate) 
                                 VALUES (@ItemID, @BatchCode, @Quantity, @PurchaseDate, @ExpiryDate)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ItemID", stock.ItemID);
                        command.Parameters.AddWithValue("@BatchCode", stock.BatchCode);
                        command.Parameters.AddWithValue("@Quantity", stock.Quantity);
                        command.Parameters.AddWithValue("@PurchaseDate", stock.PurchaseDate);
                        command.Parameters.AddWithValue("@ExpiryDate", stock.ExpiryDate);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("New Stock added successfully!");
                        else
                            Console.WriteLine("Failled to add the new Stock, no rows were affected.");

                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddStock: {ex.Message}");
                throw;
            }
        }

        public List<StockDTO> GetStocksByItemID(int itemId)
        {
            List<StockDTO> stocks = new List<StockDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM Stock WHERE ItemID = @ItemID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adding the ItemID parameter to the query
                        command.Parameters.AddWithValue("@ItemID", itemId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                stocks.Add(new StockDTO
                                {
                                    StockID = reader.GetInt32(reader.GetOrdinal("StockID")),
                                    ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                                    BatchCode = reader.GetString(reader.GetOrdinal("BatchCode")),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("PurchaseDate")),
                                    ExpiryDate = reader.GetDateTime(reader.GetOrdinal("ExpiryDate"))
                                });
                            }
                        }
                        _dbConnection.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetStocksByItemID: {ex.Message}");
                throw;
            }
            return stocks;
        }

        public void ReduceStockQuantity(int stockID, int newQuantity)
        {
            try
            {
                string query = "UPDATE Stock SET Quantity = @Quantity WHERE StockID = @StockID";

                using (SqlCommand command = new SqlCommand(query, _dbConnection.GetConnection()))
                {
                    command.Parameters.AddWithValue("@Quantity", newQuantity);
                    command.Parameters.AddWithValue("@StockID", stockID);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        Console.WriteLine($"Stock ID {stockID} updated with new quantity: {newQuantity}");
                    else
                        Console.WriteLine("Failled to reduce the Stock, no rows were affected.");

                    _dbConnection.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating stock quantity: {ex.Message}");
                throw;
            }
        }
    }
}
