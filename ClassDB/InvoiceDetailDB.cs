using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store.ClassDB
{
    public static class InvoiceDetailDB
    {
        private static object invoiceDetail;

        // For Add Product into Data base
        public static int AddInvoiceDetail(InvoiceDetail invoiceDetail)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string insertStatement = "INSERT INTO tbInvoiceDetail (InvoiceID, ProductID, Quantity, UnitPrice) " +
                "VALUES (@InvoiceID, @ProductID, @Quantity, @UnitPrice)";

            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@InvoiceID", invoiceDetail.InvoiceID);
            insertCommand.Parameters.AddWithValue("@ProductID", invoiceDetail.ProductID);
            insertCommand.Parameters.AddWithValue("@Quantity", invoiceDetail.Quantity);
            insertCommand.Parameters.AddWithValue("@UnitPrice", invoiceDetail.UnitPrice);

            try
            {
                connection.Open();
                insertCommand.ExecuteNonQuery();

                return invoiceDetail.InvoiceID;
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
        public static bool DeleteInvoiceDetail(InvoiceDetail invoiceDetail)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string deleteStatement = "DELETE FROM tbInvoiceDetail WHERE InvoiceID = @InvoiceID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@InvoiceID", invoiceDetail.InvoiceID);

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
        public static int UpdateInvoiceDetail(InvoiceDetail invoiceDetail)
        {
            using (SqlConnection connection = Store2K24.GetConnection())
            {
                string updateStatement = "UPDATE tbInvoiceDetail SET ProductID = @ProductID, Quantity = @Quantity, " +
                                         "UnitPrice = @UnitPrice WHERE InvoiceID = @InvoiceID";


                SqlCommand updateCommand = new SqlCommand(updateStatement, connection);
                updateCommand.Parameters.AddWithValue("@InvoiceID", invoiceDetail.InvoiceID);
                updateCommand.Parameters.AddWithValue("@ProductID", invoiceDetail.ProductID);
                updateCommand.Parameters.AddWithValue("@Quantity", invoiceDetail.Quantity);
                updateCommand.Parameters.AddWithValue("@UnitPrice", invoiceDetail.UnitPrice);

                try
                {
                    connection.Open();
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return invoiceDetail.InvoiceID;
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
