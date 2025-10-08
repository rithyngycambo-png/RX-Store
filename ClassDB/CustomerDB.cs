using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store.ClassDB
{
    // Apply Factory Pattern. 
    public interface ICustomerFactory
    {
        Customer CreateCustomer(int customerID, string firstName, 
            string lastName, string email, string phone, string address);
    }
    public class CustomerFactory : ICustomerFactory
    {
        public Customer CreateCustomer(int customerID, string firstName, 
            string lastName, string email, string phone, string address)
        {
            return new Customer
            {
                CustomerID = customerID,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                Address = address
            };
        }
    }

    public static class CustomerDB
    {
        private static object Customer;

        private static ICustomerFactory customerFactory = new CustomerFactory();  // Use the factory here
        // ===============================================================================
        // For add Customer 
        public static int AddCustomer(Customer customer)
        {
            Customer newCustomer = customerFactory.CreateCustomer(customer.CustomerID, 
                customer.FirstName, customer.LastName, customer.Email, customer.Phone, customer.Address);
            
            SqlConnection connection = Store2K24.GetConnection();
            string insertStatement = "INSERT INTO tbCustomer (CustomerID, FirstName, " +
                "LastName, Email, Phone, Address) " +
                "VALUES (@CustomerID, @FirstName, @LastName, @Email, @Phone, @Address)";

            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
            insertCommand.Parameters.AddWithValue("@FirstName", customer.FirstName);
            insertCommand.Parameters.AddWithValue("@LastName", customer.LastName);
            insertCommand.Parameters.AddWithValue("@Email", customer.Email);
            insertCommand.Parameters.AddWithValue("@Phone", customer.Phone);
            insertCommand.Parameters.AddWithValue("@Address", customer.Address);

            try
            {
                connection.Open();
                insertCommand.ExecuteNonQuery();

                // Return the user-provided ProductID since it is not auto-generated
                return customer.CustomerID;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                connection.Close();
            }
        }

        // ====================================================================================
        // For Delete Data of Customer 
        /*
        public static bool DeleteCustomer(Customer customer)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string deleteStatement = "DELETE FROM tbCustomer WHERE CustomerID = @CustomerID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@CustomerID", customer.CustomerID);

            try
            {
                connection.Open();
                int rowsAffected = deleteCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                // Handle the exception, potentially logging it
                throw new Exception("Error deleting the customer.", ex);
            }
            finally
            {
                connection.Close();
            }
        }*/
        public static bool DeleteCustomer(int customerID)
        {
            // Use factory to create the customer (even if just for delete operation)
            Customer customerToDelete = customerFactory.CreateCustomer(customerID, "", "", "", "", "");

            SqlConnection connection = Store2K24.GetConnection();
            string deleteStatement = "DELETE FROM tbCustomer WHERE CustomerID = @CustomerID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@CustomerID", customerToDelete.CustomerID);

            try
            {
                connection.Open();
                int rowsAffected = deleteCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                // Handle the exception, potentially logging it
                throw new Exception("Error deleting the customer.", ex);
            }
            finally
            {
                connection.Close();
            }
        }


        // ===================================================================================
        // For Update Data of Customer 

        /*
        public static int UpdateCustomer(Customer customer)
        {
            
            using (SqlConnection connection = Store2K24.GetConnection())
            {
                string updateStatement = "UPDATE tbCustomer SET FirstName = @FirstName," +
                    " LastName = @LastName, Email = @Email, Phone = @Phone, Address = @Address " +
                    "WHERE CustomerID = @CustomerID";


                SqlCommand updateCommand = new SqlCommand(updateStatement, connection);
                updateCommand.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
                updateCommand.Parameters.AddWithValue("@FirstName", customer.FirstName);
                updateCommand.Parameters.AddWithValue("@LastName", customer.LastName);
                updateCommand.Parameters.AddWithValue("@Email", customer.Email);
                updateCommand.Parameters.AddWithValue("@Phone", customer.Phone);
                updateCommand.Parameters.AddWithValue("@Address", customer.Address);

                try
                {
                    connection.Open();
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return customer.CustomerID;
                    else
                        return -1; // Indicate that no rows were updated
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }


        }*/
        public static int UpdateCustomer(Customer customer)
        {
            // Use factory to create the customer (even though we only update it)
            Customer customerToUpdate = customerFactory.CreateCustomer(customer.CustomerID, customer.FirstName, customer.LastName, customer.Email, customer.Phone, customer.Address);

            using (SqlConnection connection = Store2K24.GetConnection())
            {
                string updateStatement = "UPDATE tbCustomer SET FirstName = @FirstName, " +
                    "LastName = @LastName, Email = @Email, Phone = @Phone, Address = @Address " +
                    "WHERE CustomerID = @CustomerID";

                SqlCommand updateCommand = new SqlCommand(updateStatement, connection);
                updateCommand.Parameters.AddWithValue("@CustomerID", customerToUpdate.CustomerID);
                updateCommand.Parameters.AddWithValue("@FirstName", customerToUpdate.FirstName);
                updateCommand.Parameters.AddWithValue("@LastName", customerToUpdate.LastName);
                updateCommand.Parameters.AddWithValue("@Email", customerToUpdate.Email);
                updateCommand.Parameters.AddWithValue("@Phone", customerToUpdate.Phone);
                updateCommand.Parameters.AddWithValue("@Address", customerToUpdate.Address);

                try
                {
                    connection.Open();
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return customerToUpdate.CustomerID;
                    else
                        return -1;  // Indicate that no rows were updated
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
        }


    }
}
