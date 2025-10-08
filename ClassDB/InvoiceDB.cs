using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store.ClassDB
{
    public static class InvoiceDB
    {

        private static object invoice;


        // Method For add product
        public static int AddInvoice(Invoice invoice)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string insertStatement = "INSERT INTO tbInvoice (InvoiceID, CustomerID, StaffID, InvoiceDate, PaymentMethod) " +
                "VALUES (@InvoiceID, @CustomerID, @StaffID, @InvoiceDate, @PaymentMethod)";

            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@InvoiceID", invoice.InvoiceID);
            insertCommand.Parameters.AddWithValue("@CustomerID", invoice.CustomerID);
            insertCommand.Parameters.AddWithValue("@StaffID", invoice.StaffID);
            insertCommand.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate);
            insertCommand.Parameters.AddWithValue("@PaymentMethod", invoice.PaymentMethod);

            try
            {
                connection.Open();
                insertCommand.ExecuteNonQuery();

                // Return the user-provided ProductID since it is not auto-generated
                return invoice.InvoiceID;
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

        //Method For Delete Product 
        public static bool DeleteInvoice(Invoice invoice)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string deleteStatement = "DELETE FROM tbInvoice WHERE InvoiceID = @InvoiceID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@InvoiceID", invoice.InvoiceID);

            try
            {
                connection.Open();
                int rowsAffected = deleteCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                // Handle the exception, potentially logging it
                throw new Exception("Error deleting the invoice.", ex);
            }
            finally
            {
                connection.Close();
            }
        }


        //  Method for Update Data 
        public static int UpdateInvoice(Invoice invoice)
        {
            using (SqlConnection connection = Store2K24.GetConnection())
            {
                string updateStatement = "UPDATE tbInvoice SET CustomerID = @CustomerID, StaffID = @StaffID, " +
                                         "InvoiceDate = @InvoiceDate, PaymentMethod = @PaymentMethod " +
                                         "WHERE InvoiceID = @InvoiceID";

                SqlCommand updateCommand = new SqlCommand(updateStatement, connection);
                updateCommand.Parameters.AddWithValue("@InvoiceID", invoice.InvoiceID);
                updateCommand.Parameters.AddWithValue("@CustomerID", invoice.CustomerID);
                updateCommand.Parameters.AddWithValue("@StaffID", invoice.StaffID);
                updateCommand.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate);
                updateCommand.Parameters.AddWithValue("@PaymentMethod", invoice.PaymentMethod);

                try
                {
                    connection.Open();
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return invoice.InvoiceID;
                    else
                        return -1; // Indicate that no rows were updated
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
        }
    }
}
