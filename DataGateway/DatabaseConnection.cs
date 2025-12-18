using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace SYOS_POS.DataGateway
{
    public class DatabaseConnection
    {
        private static DatabaseConnection _instance;
        private static DatabaseConnection _pooledInstance;

        private readonly SqlConnection _sqlConnection;
        private readonly string _connectionString;

        // For connection pooling
        private readonly Queue<SqlConnection> _availableConnections;
        private readonly List<SqlConnection> _usedConnections;
        private readonly int _maxPoolSize;
        private readonly bool _useConnectionPool;

        // Constructor for the default connection (non-pooled)
        private DatabaseConnection()
        {
            _connectionString = "Data Source=DESKTOP-AGAAGFH;Initial Catalog=syos_store;Integrated Security=True;Encrypt=False";
            _sqlConnection = new SqlConnection();
            _useConnectionPool = false;
        }

        // Constructor for the connection pool
        private DatabaseConnection(int maxPoolSize)
        {
            _connectionString = "Data Source=DESKTOP-AGAAGFH;Initial Catalog=syos_store;Integrated Security=True;Encrypt=False";
            _maxPoolSize = maxPoolSize;
            _useConnectionPool = true;

            _availableConnections = new Queue<SqlConnection>();
            _usedConnections = new List<SqlConnection>();

            // Pre-initialize the connection pool
            for (int i = 0; i < _maxPoolSize; i++)
            {
                var connection = CreateNewConnection();
                _availableConnections.Enqueue(connection);
            }
        }

        // Singleton for non-pooled connections
        public static DatabaseConnection GetInstance()
        {
            if (_instance == null)
            {
                _instance = new DatabaseConnection();
            }
            return _instance;
        }

        // Singleton for pooled connections
        public static DatabaseConnection GetInstance(int maxPoolSize)
        {
            if (_pooledInstance == null)
            {
                _pooledInstance = new DatabaseConnection(maxPoolSize);
            }
            return _pooledInstance;
        }

        public SqlConnection GetConnection()
        {
            if (_useConnectionPool)
            {
                lock (_availableConnections)
                {
                    if (_availableConnections.Count > 0)
                    {
                        var connection = _availableConnections.Dequeue();

                        // Check if the connection is still valid
                        if (connection.State == ConnectionState.Closed || connection.State == ConnectionState.Broken)
                        {
                            connection.Open();
                        }

                        _usedConnections.Add(connection);
                        return connection;
                    }
                    else
                    {
                        throw new InvalidOperationException("No available connections in the pool.");
                    }
                }
            }
            else
            {
                if (_sqlConnection.State != ConnectionState.Open)
                {
                    _sqlConnection.ConnectionString = _connectionString;
                    _sqlConnection.Open();
                }
                return _sqlConnection;
            }
        }

        public void ReleaseConnection(SqlConnection connection)
        {
            if (_useConnectionPool)
            {
                lock (_availableConnections)
                {
                    if (_usedConnections.Contains(connection))
                    {
                        _usedConnections.Remove(connection);
                        _availableConnections.Enqueue(connection);
                    }
                    else
                    {
                        throw new InvalidOperationException("This connection was not acquired from the pool.");
                    }
                }
            }
            else
            {
                throw new InvalidOperationException("ReleaseConnection is not supported for non-pooled connections.");
            }
        }

        public void CloseConnection()
        {
            if (_useConnectionPool)
            {
                lock (_availableConnections)
                {
                    foreach (var connection in _availableConnections)
                    {
                        connection.Close();
                    }

                    foreach (var connection in _usedConnections)
                    {
                        connection.Close();
                    }

                    _availableConnections.Clear();
                    _usedConnections.Clear();
                }
            }
            else
            {
                if (_sqlConnection != null && _sqlConnection.State == ConnectionState.Open)
                {
                    _sqlConnection.Close();
                }
            }
        }

        private SqlConnection CreateNewConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
