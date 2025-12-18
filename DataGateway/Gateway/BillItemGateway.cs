using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SYOS_POS.DTO;

namespace SYOS_POS.DataGateway.Gateway
{
    public class BillItemGateway
    {
        private readonly DatabaseConnection _dbConnection;

        public BillItemGateway()
        {
            _dbConnection = DatabaseConnection.GetInstance();
        }

        public void AddBillItem(BillItemDTO billItem)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = @"INSERT INTO BillItem (BillID, ItemID, Quantity, TotalPrice) 
                                 VALUES (@BillID, @ItemID, @Quantity, @TotalPrice)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BillID", billItem.BillID);
                        command.Parameters.AddWithValue("@ItemID", billItem.ItemID);
                        command.Parameters.AddWithValue("@Quantity", billItem.Quantity);
                        command.Parameters.AddWithValue("@TotalPrice", billItem.TotalPrice);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddBillItem: {ex.Message}");
                throw;
            }
        }

        public List<BillItemDTO> GetBillItemsByBillID(int billID)
        {
            List<BillItemDTO> billItems = new List<BillItemDTO>();
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    string query = "SELECT * FROM BillItem WHERE BillID = @BillID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BillID", billID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                billItems.Add(new BillItemDTO
                                {
                                    BillItemID = reader.GetInt32(reader.GetOrdinal("BillItemID")),
                                    BillID = reader.GetInt32(reader.GetOrdinal("BillID")),
                                    ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    TotalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBillItemsByBillID: {ex.Message}");
                throw;
            }
            return billItems;
        }
    }
}
