using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace ScheduleNow.Data
{
    public static class CustomerRepo
    {
        public static DataTable GetCustomers()
        {
            string query = @"
                        SELECT c.customerId, c.customerName,
                            a.address, a.address2,
                            ci.city, co.country,
                            a.postalCode, a.phone
                        FROM customer c
                        JOIN address a ON c.addressId = a.addressId
                        JOIN city ci ON a.cityId = ci.cityId
                        JOIN country co ON ci.countryId = co.countryId";

            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    DataTable customers = new DataTable();
                    adapter.Fill(customers);

                    return customers;
                }
            }
        }

        private static int GetOrCreateCountry(MySqlConnection connection, MySqlTransaction transaction, string country)
        {
            string query = @"SELECT countryId FROM country WHERE country = @country";

            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@country", country);

                object result = command.ExecuteScalar();

                if(result != null)
                {
                    return Convert.ToInt32(result);
                }
            }

            string insert = @"INSERT INTO country (country, createDate, createdBy, lastUpdate, lastUpdateBy)
                    VALUES (@country, UTC_TIMESTAMP(), 'test', UTC_TIMESTAMP(), 'test')
                    ";

            using (MySqlCommand command = new MySqlCommand(insert, connection, transaction))
            {
                command.Parameters.AddWithValue("@country", country);

                command.ExecuteNonQuery();

                return (int)command.LastInsertedId;
            }
        }


        private static int GetOrCreateCity(MySqlConnection connection, MySqlTransaction transaction, string city, int countryId)
        {
            string query = @"SELECT cityId FROM city WHERE city = @city AND countryId = @countryId";

            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@city", city);
                command.Parameters.AddWithValue("@countryId", countryId);

                object result = command.ExecuteScalar();

                if(result != null)
                {
                    return Convert.ToInt32(result);
                }
            }

            string insert = @"INSERT INTO city (city, countryId, createDate, createdBy, lastUpdate, lastUpdateBy) 
                           VALUES(@city, @countryId, UTC_TIMESTAMP(), 'test', UTC_TIMESTAMP(), 'test')
                        ";

            using (MySqlCommand command = new MySqlCommand(insert, connection, transaction))
            {
                command.Parameters.AddWithValue("@city", city);
                command.Parameters.AddWithValue("@countryId", countryId);

                command.ExecuteNonQuery();

                return (int)command.LastInsertedId;
            }
        }

        private static int InsertAddress(
            MySqlConnection connection, 
            MySqlTransaction transaction,
            string address,
            string address2,
            int cityId,
            string postalCode,
            string phone
            )
        {
            string query = @"INSERT INTO address (address, address2, cityId, postalCode, phone, createDate, createdBy, lastUpdate,lastupdateBy)
                        VALUES(@address, @address2, @cityId, @postalCode, @phone, UTC_TIMESTAMP(), 'test', UTC_TIMESTAMP(), 'test')
                        ";

            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@address", address);
                command.Parameters.AddWithValue("@address2", address2);
                command.Parameters.AddWithValue("@cityId", cityId);
                command.Parameters.AddWithValue("@postalCode", postalCode);
                command.Parameters.AddWithValue("@phone", phone);

                command.ExecuteNonQuery();

                return (int)command.LastInsertedId;
            }
        }

        private static void InsertCustomer(MySqlConnection connection, MySqlTransaction transaction, string customerName, int addressId)
        {
            string query = @"INSERT INTO customer (customerName, addressId, active, createDate, createdBy, lastUpdate, lastUpdateBy)
                            VALUES(@customerName, @addressId, 1, UTC_TIMESTAMP(), 'test', UTC_TIMESTAMP(), 'test')";

            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@customerName", customerName);
                command.Parameters.AddWithValue("@addressId", addressId);

                command.ExecuteNonQuery();
            }
        }

        private static int GetCustomerAddressId(MySqlConnection connection, MySqlTransaction transaction, int customerId)
        {
            string query = @"SELECT addressId FROM customer WHERE customerId = @customerId";
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@customerId", customerId);

                object result = command.ExecuteScalar();

                if (result == null)
                {
                    throw new InvalidOperationException("Customer not found.");
                }
                return Convert.ToInt32(result);
            }
        }
        private static void UpdateAddress(MySqlConnection connection, MySqlTransaction transaction, int addressId, string address, string address2, int cityId, string postalCode, string phone)
        {
            string query = @"UPDATE address SET address = @address, address2 = @address2, cityId = @cityid, postalCode = @postalCode, phone = @phone, lastUpdate = UTC_TIMESTAMP(), lastUpdateBy = 'test' WHERE addressId = @addressId";
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@address", address);
                command.Parameters.AddWithValue("@address2", address2);
                command.Parameters.AddWithValue("@cityId", cityId);
                command.Parameters.AddWithValue("@postalCode", postalCode);
                command.Parameters.AddWithValue("@phone", phone);
                command.Parameters.AddWithValue("@addressId", addressId);

                command.ExecuteNonQuery();
            }
        }

        public static void AddCustomer(string customerName, string address, string address2, string city, string country, string postalCode, string phone)
        {
            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int countryId = GetOrCreateCountry(connection, transaction, country);
                        int cityId = GetOrCreateCity(connection, transaction, city, countryId);
                        int addressId = InsertAddress(connection, transaction, address, address2, cityId, postalCode, phone);
                        InsertCustomer(connection, transaction, customerName, addressId);

                        transaction.Commit();
                    } catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }



        public static void UpdateCustomer(
            int customerId,
            string customerName,
            string address,
            string address2,
            string city,
            string country,
            string postalCode,
            string phone
                
            )
        {
            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int addressId = GetCustomerAddressId(connection, transaction, customerId);
                        int countryId = GetOrCreateCountry(connection, transaction, country);
                        int cityId = GetOrCreateCity(connection, transaction, city, countryId);
                        UpdateAddress(connection, transaction, addressId, address, address2, cityId, postalCode, phone);
                        string query = @"UPDATE customer SET customerName = @customerName,
                            lastUpdate = UTC_TIMESTAMP(), lastUpdateBy = 'test'
                            WHERE customerId = @customerId";

                        using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@customerName", customerName);
                            command.Parameters.AddWithValue("@customerId", customerId);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        
                    } catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void DeleteCustomer(int customerId)
        {
            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"DELETE FROM customer WHERE customerId = @customerId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);
                    command.ExecuteNonQuery();
                }
            }
        }

    }

}
