using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using SYOS_POS.DTO;

namespace SYOS_POS.DataGateway.Gateway
{
    internal class CustomerGateway
    {
        private DatabaseConnection _dbConnection;

        public CustomerGateway()
        {
            _dbConnection = DatabaseConnection.GetInstance();
        }

        public CustomerDTO GetCustomerByEmail(string email)
        {
            CustomerDTO customer = null;
            SqlDataReader reader = null;
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "SELECT * FROM Customer WHERE Email = @Email";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", email);
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    customer = new CustomerDTO
                    {
                        CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                        Password = reader.GetString(reader.GetOrdinal("Password"))
                    };
                }

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                reader?.Close();
                _dbConnection.CloseConnection();
            }

            return customer;
        }

        public CustomerDTO GetCustomerByPhoneNumber(string phone)
        {
            CustomerDTO customer = null;
            SqlDataReader reader = null;
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "SELECT * FROM Customer WHERE PhoneNumber = @PhoneNumber";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PhoneNumber", phone);
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    customer = new CustomerDTO
                    {
                        CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                        Password = reader.GetString(reader.GetOrdinal("Password"))
                    };
                }

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                reader?.Close();
                _dbConnection.CloseConnection();
            }

            return customer;
        }

        public CustomerDTO GetCustomerById(int id)
        {
            CustomerDTO customer = null;
            SqlDataReader reader = null;
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "SELECT * FROM Customer WHERE CustomerID = @CustomerID";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CustomerID", id);
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    customer = new CustomerDTO
                    {
                        CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                        Password = reader.GetString(reader.GetOrdinal("Password"))
                    };
                }

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            finally
            {
                reader?.Close();
                _dbConnection.CloseConnection();
            }

            return customer;
        }

        public void AddCustomer(CustomerDTO customer)
        {
            SqlConnection connection = _dbConnection.GetConnection();
            string query = "INSERT INTO Customer (Name, Email, PhoneNumber, Password) VALUES (@Name, @Email, @PhoneNumber, @Password)";

            try
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", customer.Name);
                command.Parameters.AddWithValue("@Email", customer.Email);
                command.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber);
                command.Parameters.AddWithValue("@Password", customer.Password);
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                    Console.WriteLine("New Customer added successfully");
                else
                    Console.WriteLine("Failled to add the new Customer, no rows were affected.");

                _dbConnection.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}
