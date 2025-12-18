using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using SYOS_POS.DTO;

namespace SYOS_POS.DataGateway.Gateway
{
    internal class ItemGateway
    {
        private DatabaseConnection _dbConnection;

        public ItemGateway()
        {
            _dbConnection = DatabaseConnection.GetInstance();
        }

        public List<ItemDTO> GetAllItems()
        {
            List<ItemDTO> items = new List<ItemDTO>();
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "SELECT * FROM Item";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    items.Add(new ItemDTO
                    {
                        ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Category = reader.GetString(reader.GetOrdinal("Category"))
                    });
                }

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return items;
        }

        public ItemDTO GetItemByCode(string code)
        {
            ItemDTO item = null;
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "SELECT * FROM Item WHERE Code = @Code";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Code", code);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    item = new ItemDTO
                    {
                        ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Category = reader.GetString(reader.GetOrdinal("Category"))
                    };
                }

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return item;
        }

        public ItemDTO GetItemByID(int id)
        {
            ItemDTO item = null;
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "SELECT * FROM Item WHERE ItemID = @id";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    item = new ItemDTO
                    {
                        ItemID = reader.GetInt32(reader.GetOrdinal("ItemID")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Category = reader.GetString(reader.GetOrdinal("Category"))
                    };
                }

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            return item;
        }

        public void AddItem(ItemDTO item)
        {
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "INSERT INTO Item (Code, Name, Price, Description, Category) VALUES (@Code, @Name, @Price, @Description, @Category)";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Code", item.Code);
                command.Parameters.AddWithValue("@Name", item.Name);
                command.Parameters.AddWithValue("@Price", item.Price);
                command.Parameters.AddWithValue("@Description", item.Description);
                command.Parameters.AddWithValue("@Category", item.Category);
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                    Console.WriteLine("New Item added successfully!");
                else
                    Console.WriteLine("Failled to add the new Item, no rows were affected.");

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        public void UpdateItem(ItemDTO item)
        {
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "UPDATE Item SET Name = @Name, Price = @Price, Description = @Description, Category = @Category WHERE Code = @Code";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Code", item.Code);
                command.Parameters.AddWithValue("@Name", item.Name);
                command.Parameters.AddWithValue("@Price", item.Price);
                command.Parameters.AddWithValue("@Description", item.Description);
                command.Parameters.AddWithValue("@Category", item.Category);
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Item updated successfully!");
                    Console.ResetColor();
                }
                else
                    Console.WriteLine("Failled to updated the Item, no rows were affected.");

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        public void DeleteItem(string code)
        {
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "DELETE FROM Item WHERE Code = @Code";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Code", code);
                command.ExecuteNonQuery();

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}
